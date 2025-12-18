using NAudio.Wave;

public class FileGenerator
{
    public static void GenerateFile()
    {
        string file = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "gravado.wav");
        using (var capture = new WasapiLoopbackCapture())
        {
            WaveFormat waveFormat = capture.WaveFormat;
            
            using (var writer = new WaveFileWriter(file, waveFormat))
            {
                capture.DataAvailable += (s,a) =>
                {
                    writer.Write(a.Buffer, 0, a.BytesRecorded);
                    if (writer.Position > capture.WaveFormat.AverageBytesPerSecond * 10)
                    {
                        capture.StopRecording();
                    }
                };
                capture.StartRecording();
                Thread.Sleep(11000);
            }
        }

        Console.WriteLine("Arquivo salvo exatamente aqui: " + file);
    }
}

