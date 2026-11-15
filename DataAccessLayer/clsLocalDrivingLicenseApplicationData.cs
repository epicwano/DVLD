using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Runtime.InteropServices;

namespace DataAccessLayer
{
    public class clsLocalDrivingLicenseApplicationData
    {

        public static int AddNewLocalDrivingLicenseApplication(int LicenseClassID, int ApplicationID)
        {
            int LocalDrivingLicenseApplicationID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query =
                @"
                    Insert Into LocalDrivingLicenseApplications
                    (LicenseClassID,ApplicationID)
                    Values
                    (@LicenseClassID,@ApplicationID);
                    Select SCOPE_IDENTITY();
                ";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    LocalDrivingLicenseApplicationID = insertedID;
                }
            }
            catch
            {
                //Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return LocalDrivingLicenseApplicationID;
        }

        public static DataTable GetAllLocalDrivingLicenseApplication()
        {
            DataTable dtGetAllLocalDrivingLicenseApplication = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query =
                @"
                    Select * From LocalDrivingLicenseApplications_View;
                 ";

            SqlCommand command = new SqlCommand(Query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    dtGetAllLocalDrivingLicenseApplication.Load(reader);

                reader.Close();

            }
            catch
            {
                // do something
            }
            finally
            {
                connection.Close();
            }

            return dtGetAllLocalDrivingLicenseApplication;

        }

        public static bool GetLocalDrivingLicenseApplicationByID(int LocalDrivingLicenseApplicationID, ref int ApplicationID, ref int LicenseClassID, ref int ApplicantPersonID
            , ref int ApplicationTypeID, ref float PaidFees, ref byte ApplicationStatus, ref DateTime ApplicationDate, ref DateTime LastStatusDate, ref int CreatedByUserID)
        {

            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query =
                @"
                    Select LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID,LocalDrivingLicenseApplications.ApplicationID,
                    LocalDrivingLicenseApplications.LicenseClassID,
                    Applications.ApplicantPersonID,Applications.ApplicationDate,Applications.ApplicationTypeID,
                    Applications.ApplicationStatus,Applications.LastStatusDate,Applications.PaidFees,Applications.CreatedByUserID

                    From LocalDrivingLicenseApplications inner join Applications on LocalDrivingLicenseApplications.ApplicationID = Applications.ApplicationID

                    Where LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
                 ";


            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;

                    ApplicationID = (int)reader["ApplicationID"];
                    LicenseClassID = (int)reader["LicenseClassID"];
                    ApplicantPersonID = (int)reader["ApplicantPersonID"];
                    ApplicationTypeID = (int)reader["ApplicationTypeID"];
                    PaidFees = Convert.ToSingle(reader["PaidFees"]);
                    ApplicationStatus = (byte)reader["ApplicationStatus"];
                    ApplicationDate = (DateTime)reader["ApplicationDate"];
                    LastStatusDate = (DateTime)reader["LastStatusDate"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                }

                reader.Close();
            }
            catch
            {
                // do something
            }
            finally
            {
                connection.Close();
            }

            return IsFound;
        }


        public static int CheckIfThereIsPreviousApplicationNotCompletedOrCancelled(int ApplicantPersonID,int LicenseClassID)
        {
            int PreviousLDLAppID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query =
                @"
                    Select Top 1 LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID From Applications inner join 
                    LocalDrivingLicenseApplications on 
                    Applications.ApplicationID = LocalDrivingLicenseApplications.ApplicationID
                    Where ApplicantPersonID = @ApplicantPersonID AND LicenseClassID = @LicenseClassID AND ApplicationStatus = 1;
                 ";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if (Result != null && int.TryParse(Result.ToString(), out int ID))
                    PreviousLDLAppID = ID;
                else
                    PreviousLDLAppID = -1;

            }
            catch
            {
                // 
            }
            finally
            {
                connection.Close();
            }

            return PreviousLDLAppID;

        }
    }
}
