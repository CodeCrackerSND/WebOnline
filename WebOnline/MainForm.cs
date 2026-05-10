/*
 * Created by SharpDevelop.
 * User: Elev
 * Date: 29.04.2026
 * Time: 17:32
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Net.NetworkInformation;
	
namespace WebOnline
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}

public static string DownloadString (string address)
{
    WebClient client = new WebClient();
    try
    {
    return client.DownloadString(address);
    }
    catch
    {
    return "";
    }


}
        
public static int FailedCount = 0;
bool WebPageWorking(string Website)
{
			
			System.Threading.Thread.Sleep(20);

			if (!NetworkInterface.GetIsNetworkAvailable())  // Network does not available.
			{
			label2.Text = "Internet not available!";
			label2.ForeColor=Color.Red;
			FailedCount++;
			return false;
			}
			
			string mainPageUrl = "";
			
			try
			{
			mainPageUrl = new Uri(Website).GetLeftPart(UriPartial.Authority);
			}
			catch
			{				
				return false;
			}
			
			if (!CheckUrlStatus(mainPageUrl))
			{
			FailedCount++;
			return false;
			}
			
			string response = DownloadString(Website);
			if (string.IsNullOrEmpty(response))
			{
				FailedCount++;
				return false;
			}
			
			if (response.ToLower().Contains("error 40")||response.Contains("HTTP error"))
			{
				FailedCount++;
				return false;
			}
			
			return true;
			
}

		// https://weblogs.asp.net/varadam/hot-to-check-website-url-exists-or-not-using-c/
        protected bool CheckUrlStatus(string Website)
        {
          try
            {
                var request = WebRequest.Create(Website) as HttpWebRequest;
                request.Method = "HEAD";
                using (var response = (HttpWebResponse)request.GetResponse())
                {
                    return response.StatusCode == HttpStatusCode.OK;
                }
            }
          catch
            {
                return false;
            }
        }
        
		void Button1Click(object sender, EventArgs e)
		{
			
			if (!NetworkInterface.GetIsNetworkAvailable())  // Network does not available.
			{
			label2.Text = "Internet not available!";
			label2.ForeColor=Color.Red;
			return;
			}
			
			string inputtxt = textBox1.Text;
			if (string.IsNullOrEmpty(inputtxt))
			{
			label2.Text = "Input text is empty!";
			label2.ForeColor=Color.Red;
			return;
			}
			
			FailedCount = 0;
			textBox2.Text = "";
			
			// https://www.davidhome.net/blog/don-t-manually-change-the-tls-version-using-servicepointmanager-securityprotocol/		
// https://stackoverflow.com/questions/42964418/received-an-unexpected-eof-or-0-bytes-from-the-transport-stream-when-getting-req
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11;
			
			string splitter = ""; 
			if (inputtxt.Contains("\r\n"))
				splitter = "\r\n";
			else if (inputtxt.Contains("\n"))
				splitter = "\n";
			
			if (!string.IsNullOrEmpty(splitter))
			{  // https://stackoverflow.com/questions/2245442/split-a-string-by-another-string-in-c-sharp
			string[] splitted = inputtxt.Split(new string[] { splitter }, StringSplitOptions.None);
			foreach (string str in  splitted)
			{
			if (string.IsNullOrEmpty(str))
				continue;
			
			if (!WebPageWorking(str))
				textBox2.Text += str+Environment.NewLine;;
			}
			}
			else if (!string.IsNullOrEmpty(inputtxt))
			{
			if (!WebPageWorking(inputtxt))
				textBox2.Text += inputtxt+Environment.NewLine;
			}

		if (FailedCount==0)
		{
		label2.ForeColor=Color.Blue;
		label2.Text=string.Format("0 not working pages!", FailedCount);
		}
		else
		{
		label2.ForeColor=Color.Red;
		label2.Text=string.Format("{0} not working pages!", FailedCount);
		}


		}
		
		void Button2Click(object sender, EventArgs e)
		{
OpenFileDialog openFileDialog1 = new OpenFileDialog
    {
        InitialDirectory = @"D:\",
        Title = "Browse Text Files",

        CheckFileExists = true,
        CheckPathExists = true,

        DefaultExt = "txt",
        Filter = "txt files (*.txt)|*.txt",
        FilterIndex = 2,
        RestoreDirectory = true,

        ReadOnlyChecked = true,
        ShowReadOnly = true
    };

    if (openFileDialog1.ShowDialog() == DialogResult.OK)
    {
        string filename = openFileDialog1.FileName;
        textBox1.Text = File.ReadAllText(filename);
    }
		}
		
	}
}
