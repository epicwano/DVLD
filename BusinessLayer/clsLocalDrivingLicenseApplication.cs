using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class clsLocalDrivingLicenseApplication : clsApplication
    {

        public int LocalDrivingLicenseApplicationID { get; set; }
        public int LicenseClassID { get; set; }

        public clsLicenseClass LicenseClass;

        private clsLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID, 
            int LicenseClassID, int ApplicationID, int ApplicantPersonID, DateTime ApplicationDate,
           int ApplicationTypeID, enStatus ApplicationStatus, DateTime LastStatusDate, float PaidFees, int CreatedByUserID)
        {
            this.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            this.LicenseClassID = LicenseClassID;

            this.ApplicationID = ApplicationID;
            this.ApplicantPersonID = ApplicantPersonID;
            this.ApplicationDate = ApplicationDate;
            this.ApplicationTypeID = ApplicationTypeID;
            this.ApplicationStatus = ApplicationStatus;
            this.LastStatusDate = LastStatusDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;

            LicenseClass = clsLicenseClass.Find(LicenseClassID);
            this.ApplicationType = clsApplicationType.Find(this.ApplicationTypeID);

            Mode = enMode.Update;

        }

        public clsLocalDrivingLicenseApplication()
        {
            this.LocalDrivingLicenseApplicationID = -1;
            this.LicenseClassID = -1;

            this.ApplicationID = -1;
            this.ApplicantPersonID = -1;
            this.ApplicationDate = DateTime.Now;
            this.ApplicationTypeID = 1;
            this.ApplicationStatus = enStatus.New;
            this.LastStatusDate = DateTime.Now;
            this.PaidFees = -1;
            this.CreatedByUserID = -1;

            this.ApplicationType = clsApplicationType.Find(ApplicationTypeID);

            Mode = enMode.AddNew;

        }

        public bool AddNewLocalDrivingLicenseApplication()
        {
            this.LocalDrivingLicenseApplicationID = clsLocalDrivingLicenseApplicationData.AddNewLocalDrivingLicenseApplication(this.LicenseClassID, this.ApplicationID);

            if (this.LocalDrivingLicenseApplicationID != -1)
            {
                //Mode = enMode.Update;
                return true;
            }
            else
                return false;
        }

        public static DataTable GetAllLocalDrivingLicenseApplication()
        {
            return clsLocalDrivingLicenseApplicationData.GetAllLocalDrivingLicenseApplication();
        }

        public static clsLocalDrivingLicenseApplication FindLocalDrivingLicenseApplicationByID(int LocalDrivingLicenseApplicationID)
        {
            bool IsFound = false;
            int LicenseClassID = -1, ApplicationID = -1, ApplicantPersonID = -1, ApplicationTypeID = -1, CreatedByUserID = -1;
            float PaidFees = -1;
            byte ApplicationStatus = 0;
            DateTime ApplicationDate = DateTime.Now, LastStatusDate = DateTime.Now;

            IsFound = clsLocalDrivingLicenseApplicationData.GetLocalDrivingLicenseApplicationByID(LocalDrivingLicenseApplicationID, ref ApplicationID, ref LicenseClassID, ref ApplicantPersonID,
                ref ApplicationTypeID, ref PaidFees, ref ApplicationStatus, ref ApplicationDate, ref LastStatusDate, ref CreatedByUserID);

            if (IsFound)
                return new clsLocalDrivingLicenseApplication(LocalDrivingLicenseApplicationID,LicenseClassID,ApplicationID,ApplicantPersonID
                    ,ApplicationDate,ApplicationTypeID,(enStatus)ApplicationStatus,LastStatusDate,PaidFees,CreatedByUserID);
            else
                return null;


        }

        public static int CheckIfThereIsPreviousApplicationNotCompletedOrCancelled(int ApplicantPersonID,int LicenseClassID)
        {
            return clsLocalDrivingLicenseApplicationData.CheckIfThereIsPreviousApplicationNotCompletedOrCancelled(ApplicantPersonID,LicenseClassID);
        }


    }
}
