using System;
using System.Collections.Generic;

namespace StudyTasks
{
    public interface ITaskState
    {
        string Name { get; }
        void Complete(StudyTask task);
        void Submit(StudyTask task);
        void Check(StudyTask task);
        void Expire(StudyTask task);
    }

    // Базовий стан: за замовчуванням дія заборонена
    public abstract class TaskState : ITaskState
    {
        public abstract string Name { get; }
        public virtual void Complete(StudyTask task) { Deny("виконати"); }
        public virtual void Submit(StudyTask task) { Deny("здати"); }
        public virtual void Check(StudyTask task) { Deny("перевірити"); }
        public virtual void Expire(StudyTask task) { Deny("прострочити"); }
        private void Deny(string action)
        {
            throw new InvalidOperationException(
                "Неможливо " + action + " у стані «" + Name + "»");
        }
    }

    public sealed class IssuedState : TaskState
    {
        public override string Name { get { return "Видано"; } }
        public override void Complete(StudyTask t) { t.ChangeTo(new DoneState()); }
        public override void Expire(StudyTask t) { t.ChangeTo(new NotDoneState()); }
    }

    public sealed class DoneState : TaskState
    {
        public override string Name { get { return "Виконано"; } }
        public override void Submit(StudyTask t) { t.ChangeTo(new SubmittedState()); }
        public override void Expire(StudyTask t) { t.ChangeTo(new NotDoneState()); }
    }

    public sealed class SubmittedState : TaskState
    {
        public override string Name { get { return "Здано на перевірку"; } }
        public override void Check(StudyTask t) { t.ChangeTo(new CheckedState()); }
    }

    public sealed class CheckedState : TaskState
    {
        public override string Name { get { return "Перевірено"; } }
        public override void Submit(StudyTask t)
        {
            t.ChangeTo(new ResubmittedState());
        }
    }

    public sealed class ResubmittedState : TaskState
    {
        public override string Name
        {
            get { return "Повторно вислано на перевірку"; }
        }
        public override void Check(StudyTask t) { t.ChangeTo(new CheckedState()); }
    }

    public sealed class NotDoneState : TaskState
    {
        public override string Name { get { return "Не виконано"; } }
    }

    // Контекст
    public sealed class StudyTask
    {
        private readonly List<string> history = new List<string>();
        public string Title { get; private set; }
        public ITaskState State { get; private set; }
        public IList<string> History { get { return history.AsReadOnly(); } }

        public StudyTask(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Порожня назва", "title");
            Title = title;
            ChangeTo(new IssuedState());
        }

        internal void ChangeTo(ITaskState state)
        {
            State = state;
            history.Add(state.Name);
        }

        public void Complete() { State.Complete(this); }
        public void Submit() { State.Submit(this); }
        public void Check() { State.Check(this); }
        public void Expire() { State.Expire(this); }
        public override string ToString() { return Title + ": " + State.Name; }
    }

    // Singleton: єдина точка доступу до бібліотеки
    public sealed class TaskRegistry
    {
        private static readonly Lazy<TaskRegistry> instance =
            new Lazy<TaskRegistry>(() => new TaskRegistry());
        public static TaskRegistry Instance { get { return instance.Value; } }
        private TaskRegistry() { }
        public StudyTask Create(string title) { return new StudyTask(title); }
    }
}
