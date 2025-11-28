namespace DesignPattern.Observer
{
    public class ConcreteObserver : IObserver
    {
        public string UserName { get; private set; }

        public ConcreteObserver(string userName)
        {
            UserName = userName;
        }
        
        public void AddSubscriber(Subject subject)
        {
            subject.RegisterObserver(this);
        }
        
        public void RemoveSubscriber(Subject subject)
        {
            subject.RemoveObserver(this);
        }
        
        public void Update(string availability)
        {
            System.Console.WriteLine("Hey " + UserName + ", notification received. Product is now : " + availability);
        }
    }
}
