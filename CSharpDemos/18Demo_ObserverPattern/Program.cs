namespace _18Demo_ObserverPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var channel = new YouTubeChannel("BVS");

            var john = new Subscriber("John");
            var alice = new Subscriber("Alice");
            var david = new Subscriber("David");

            // Subscribe
            channel.NewVideoUploaded += john.ReceiveNotifications;
            channel.NewVideoUploaded += alice.ReceiveNotifications;
            channel.NewVideoUploaded += david.ReceiveNotifications;
            
            // we are notifying all subscribers
            channel.UploadVideo("about Observer Design Pattern");

            Console.WriteLine("\n\nAlice has unsubcribed to channel \n");
            channel.NewVideoUploaded -= alice.ReceiveNotifications;
            var tom = new Subscriber("Tom");
            channel.NewVideoUploaded += tom.ReceiveNotifications;
            channel.NewVideoUploaded += alice.ReceiveNotifications;

            channel.UploadVideo("Factory Design Pattern");
        }
    }

    // Subject / Publisher
    public class YouTubeChannel
    {
        private string _ChannelName;
        public YouTubeChannel(string name)
        {
            _ChannelName = name;
        }
        // Delegate
        public delegate void VideoUploadedHandler(string videoTitle);

        // Event
        public event VideoUploadedHandler NewVideoUploaded;

        public void UploadVideo(string videoTitle)
        {
            Console.WriteLine($"\n{_ChannelName} uploaded a new video: {videoTitle}");
            // I can raise an event

            NewVideoUploaded?.Invoke(videoTitle);
        }
    }

    // Observer
    public class Subscriber
    {
        private string _SubscriberName;
        public Subscriber(string name)
        {
            _SubscriberName = name;
        }

        public void ReceiveNotifications(string videoTitle)
        {

            // notifications can be sent vis mobile app, or web app
            Console.WriteLine($"{_SubscriberName}: you have received notification: New video uploaded - {videoTitle}");
        }

    }
}
