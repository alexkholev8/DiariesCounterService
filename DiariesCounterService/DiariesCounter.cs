using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.ServiceModel;
using System.ServiceModel.Description;
using System.Windows.Forms;
using WcfService = WcfDiariesCounterServiceLibrary.DiariesCounter;
using WcfIService = WcfDiariesCounterServiceLibrary.IDiariesCounter;

namespace DiariesCounterService
{
    public partial class DiariesCounter : ServiceBase
    {
        private const string DEFAULT_HTTP_BASE_ADDRESS = "http://localhost:8732/Design_Time_Addresses/WcfDiariesCounterServiceLibrary/DiariesCounter/";
        private bool blnAddTcpMode = false;
        private bool blnIsTestMode = false;

        ServiceHost svcHost;

#region OptionalArgs
        private int custCode;
        private string addnData;
        private string progType;
#endregion OptionalArgs

        public DiariesCounter()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            if (blnIsTestMode)
                MessageBox.Show("START Service Host");
            string error = null;
            // InitializeParameters(args);
            if (svcHost != null)
            {
                svcHost.Close();
                svcHost = null;
            }

            try
            {
                StartServiceHost();
                if (blnIsTestMode)  // for test purposes only
                {
                    custCode = 111; 
                    addnData = "lenses order";
                    progType = "optica";
                    WcfService service = new WcfService();
                    int test = service.UpdateRemoteDiariesReports(custCode, addnData, progType);
                    MessageBox.Show(test.ToString());
                }
            }
            catch (ApplicationException ex)
            {
                error = ex.Message.ToString();
            }
            catch (InvalidOperationException ex)
            {
                error = ex.Message.ToString();
            }
            catch (EndpointNotFoundException ex)
            {
                error = ex.Message.ToString();
            }
            catch (ServiceActivationException ex)
            {
                error = ex.Message.ToString();
            }
            catch (Exception ex)
            {
                error = ex.Message.ToString();
            }
            finally
            {
                if (!string.IsNullOrEmpty(error))
                    MessageBox.Show(error);
            }
            
        }

        private void InitializeParameters(string[] args)
        {
            base.OnStart(args);
            if (args != null && args.Length != 0)
            {
                for (int index = 0; index < args.Length; index++)
                {
                    switch (index)
                    {
                        case 0:
                            custCode = Convert.ToInt32(args[index]);
                            break;
                        case 1:
                            addnData = args[index];
                            break;
                        case 2:
                            progType = args[index];
                            break;
                    }
                }   
            }
            addnData = addnData ?? "lenses order";
            progType = progType ?? "optica";
            if (blnIsTestMode)
            {
                if (svcHost.State == CommunicationState.Opened)
                    MessageBox.Show("Opened:\nCustCode = " +
                        custCode.ToString() +
                        ";\nAdditionalData = " + addnData +
                        ";\nProgType = " + progType);
            }
        }

        private void StartServiceHost()
        {
            string strAdrHTTP = DEFAULT_HTTP_BASE_ADDRESS;  // "http://localhost:8732/Design_Time_Addresses/WcfDiariesCounterServiceLibrary/DiariesCounter/";
            string strAdrTCP = DEFAULT_HTTP_BASE_ADDRESS.Replace("http", "net.tcp");    // "net.tcp://localhost:8732/Design_Time_Addresses/WcfDiariesCounterServiceLibrary/DiariesCounter/";

            Uri[] adrbase = { new Uri(strAdrHTTP), new Uri(strAdrTCP) };

            if (blnIsTestMode) 
                MessageBox.Show("Define Service Host");
            if (blnAddTcpMode)
            {
                svcHost = new ServiceHost(typeof(WcfService), adrbase);
            }
            else
            {
                svcHost = new ServiceHost(typeof(WcfService), new Uri(strAdrHTTP));
            }
            

            if (blnIsTestMode) 
                MessageBox.Show("Define Service Behavior");
            ServiceMetadataBehavior mBehave = new ServiceMetadataBehavior() { HttpGetEnabled = true };
            svcHost.Description.Behaviors.Add(mBehave);

            BasicHttpBinding httpb = new BasicHttpBinding();
            svcHost.AddServiceEndpoint(typeof(WcfIService), httpb, strAdrHTTP);
            //svcHost.AddServiceEndpoint(typeof(WcfService), httpb, strAdrHTTP);
            svcHost.AddServiceEndpoint(typeof(IMetadataExchange),
            MetadataExchangeBindings.CreateMexHttpBinding(), "mex");

            if (blnAddTcpMode)
            {
                NetTcpBinding tcpb = new NetTcpBinding();
                svcHost.AddServiceEndpoint(typeof(WcfIService), tcpb, strAdrTCP);
                svcHost.AddServiceEndpoint(typeof(IMetadataExchange),
                MetadataExchangeBindings.CreateMexTcpBinding(), "mex");
            }
            
            if (blnIsTestMode)
                MessageBox.Show("Opening Service Host ...");
            svcHost.Open();
            if (svcHost.State != CommunicationState.Opened)
            {
                throw new Exception("Failed to Open Service Host");
            }
        }

        protected override void OnStop()
        {
            if (svcHost != null)
            {
                svcHost.Close();
                svcHost = null;
            }
            if (blnIsTestMode)
                MessageBox.Show("SERVICE STOPPED"); 
        }
    }
}
