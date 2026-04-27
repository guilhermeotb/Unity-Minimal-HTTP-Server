using System.Net;
using System.Threading;
using UnityEngine;
using System.Text;

public class SimpleHttpServer : MonoBehaviour {
    void Start() {
        HttpListener listener = new HttpListener();
        // O 0.0.0.0 é fundamental para o Docker aceitar conexões externas
        listener.Prefixes.Add("http://*:8080/"); 
        listener.Start();
        new Thread(() => {
            while (listener.IsListening) {
                var context = listener.GetContext();
                byte[] buffer = Encoding.UTF8.GetBytes("<html><body><h1>Unity Docker Server Ativo!</h1></body></html>");
                context.Response.ContentLength64 = buffer.Length;
                context.Response.OutputStream.Write(buffer, 0, buffer.Length);
                context.Response.OutputStream.Close();
            }
        }).Start();
        Debug.Log(">>> SERVIDOR ESCUTANDO NA PORTA 8080 <<<");
    }
}
