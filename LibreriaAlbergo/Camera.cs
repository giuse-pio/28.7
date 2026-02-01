namespace LibreriaAlbergo
{
    public class Camera
    {
        public int NumeroCamera { get; set; }

        public string Descizione { get; set; }

        public string Tipologia { get; set; } //singola/Doppia

        public Camera()
        {
        }
        public Camera(int numeroCamera, string descizione, string tipologia)
        {
            NumeroCamera = numeroCamera;
            Descizione = descizione;
            Tipologia = tipologia;
        }
    }
}