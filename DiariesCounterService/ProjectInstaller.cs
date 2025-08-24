using System;
using System.Collections;
using System.Collections.Generic;
using System.Management;
using System.ComponentModel;
using System.Configuration.Install;
using System.Linq;
using Microsoft.Win32;

namespace DiariesCounterService
{
    [RunInstaller(true)]
    public partial class ProjectInstaller : System.Configuration.Install.Installer
    {
        public ProjectInstaller()
        {
            InitializeComponent();
        //  SetDesktopInteractionAllowance();
        }
        
        // methods added on 11/12/2013 : //////////////////////////////////////////////////////////
        private void serviceProcessInstaller_Committed(object sender, InstallEventArgs e)
        {
            ConnectionOptions coOptions = new ConnectionOptions();
            coOptions.Impersonation = ImpersonationLevel.Impersonate;
            ManagementScope mgmtScope = new ManagementScope(@"root\CIMV2", coOptions);
            mgmtScope.Connect();
            ManagementObject wmiService;
            wmiService = new ManagementObject("Win32_Service.Name='" + DiariesCounter.ServiceName + "'");
            ManagementBaseObject InParam = wmiService.GetMethodParameters("Change");
            InParam["DesktopInteract"] = true;
            try
            {
                ManagementBaseObject OutParam = wmiService.InvokeMethod("Change", InParam, null);
                var output = Convert.ToInt32(OutParam.Properties["ReturnValue"].Value);
                if (output != 0)
                    throw new Exception(string.Format("FAILED with code {0}", output));
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format("FAILED: {0}", ex.Message));
            }
            finally
            {
                wmiService.Dispose();
            }
        }

        private void SetDesktopInteractionAllowance()
        {
            // Here is where we set the bit on the value in the registry.
            // Grab the subkey to our service
            string subKey = @"SYSTEM\CurrentControlSet\Services\{0}" + DiariesCounter.ServiceName;
            RegistryKey ckey = Registry.LocalMachine.OpenSubKey(subKey, true);

            // Good to always do error checking!
            if (ckey != null)
            {
                // Ok now lets make sure the "Type" value is there, 
                //and then do our bitwise operation on it.
                if (ckey.GetValue("Type") != null)
                {
                    ckey.SetValue("Type", ((int)ckey.GetValue("Type") | 256));
                }
            }
        }
        // end methods added //////////////////////////////////////////////////////////////////////
    }
}
