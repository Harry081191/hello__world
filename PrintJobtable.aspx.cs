using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.IO; 
using System.Data.SqlClient;
using NetTools;
using System.Web.Mail;
using iTextSharp.text;
using iTextSharp.text.pdf;


namespace ApplicationForm
{
	/// <summary>
	/// PrintJobtable 的摘要描述。
	/// </summary>
	public class PrintJobtable : System.Web.UI.Page
	{
		protected System.Web.UI.WebControls.Button Button1;
		protected System.Web.UI.WebControls.Table Table1;
		protected System.Web.UI.WebControls.Label LB_personid;
		protected System.Web.UI.WebControls.Label LB_name;
		protected System.Web.UI.WebControls.Label LB_title;
		protected System.Web.UI.WebControls.Label LB_sex;
		protected System.Web.UI.WebControls.Label LB_birthdayy;
		protected System.Web.UI.WebControls.Label LB_birthdaym;
		protected System.Web.UI.WebControls.Label LB_birthdayd;
		protected System.Web.UI.WebControls.Label LB_permzip;
		protected System.Web.UI.WebControls.Label LB_permadd;
		protected System.Web.UI.WebControls.Label LB_homezip;
		protected System.Web.UI.WebControls.Label LB_homeadd;
		protected System.Web.UI.WebControls.Label LB_permtel;
		protected System.Web.UI.WebControls.Label LB_hometelday;
		protected System.Web.UI.WebControls.Label LB_hometelnight;
		protected System.Web.UI.WebControls.Label LB_mobile;
		protected System.Web.UI.WebControls.Label LB_armstype;
		protected System.Web.UI.WebControls.Label LB_firstschool;
		protected System.Web.UI.WebControls.Label LB_firstdepartment;
		protected System.Web.UI.WebControls.Label LB_firstgraduate;
		protected System.Web.UI.WebControls.Label LB_firststarty;
		protected System.Web.UI.WebControls.Label LB_firststartm;
		protected System.Web.UI.WebControls.Label LB_firstclass;
		protected System.Web.UI.WebControls.Label LB_firstlev;
		protected System.Web.UI.WebControls.Label LB_secondstarty;
		protected System.Web.UI.WebControls.Label LB_secondstartm;
		protected System.Web.UI.WebControls.Label LB_secondendm;
		protected System.Web.UI.WebControls.Label LB_secondclass;
		protected System.Web.UI.WebControls.Label LB_secondlev;
		protected System.Web.UI.WebControls.Label LB_huexpname1;
		protected System.Web.UI.WebControls.Label LB_huexpserve1;
		protected System.Web.UI.WebControls.Label LB_huexppay1;
		protected System.Web.UI.WebControls.Label LB_huexpstart1y;
		protected System.Web.UI.WebControls.Label LB_huexpstart1m;
		protected System.Web.UI.WebControls.Label LB_huexpend1y;
		protected System.Web.UI.WebControls.Label LB_huexpend1m;
		protected System.Web.UI.WebControls.Label LB_huexpleave1;
		protected System.Web.UI.WebControls.Label LB_huexpname2;
		protected System.Web.UI.WebControls.Label LB_huexpserve2;
		protected System.Web.UI.WebControls.Label LB_huexppay2;
		protected System.Web.UI.WebControls.Label LB_huexpstart2y;
		protected System.Web.UI.WebControls.Label LB_huexpstart2m;
		protected System.Web.UI.WebControls.Label LB_huexpend2y;
		protected System.Web.UI.WebControls.Label LB_huexpend2m;
		protected System.Web.UI.WebControls.Label LB_huexpleave2;
		protected System.Web.UI.WebControls.Label LB_health;
		protected System.Web.UI.WebControls.Label LB_will;
		protected System.Web.UI.WebControls.Label LB_isgov;
		protected System.Web.UI.WebControls.Label LB_govstarty;
		protected System.Web.UI.WebControls.Label LB_govstartm;
		protected System.Web.UI.WebControls.Label LB_govendy;
		protected System.Web.UI.WebControls.Label LB_govendm;
		protected System.Web.UI.WebControls.Label LB_isretiremny;
		protected System.Web.UI.WebControls.Table Table2;
		protected System.Web.UI.WebControls.Label LB_firstendy;
		protected System.Web.UI.WebControls.Label LB_firstendm;
		protected System.Web.UI.WebControls.Label LB_secondendy;
		protected System.Web.UI.WebControls.Label LB_personid2;
		protected System.Web.UI.WebControls.Label LB_name2;
		protected System.Web.UI.WebControls.Label LB_title2;
		protected System.Web.UI.WebControls.Label LB_homezip2;
		protected System.Web.UI.WebControls.Label LB_homeadd2;
		protected System.Web.UI.WebControls.Label LB_name3;
		protected System.Web.UI.WebControls.Label LB_title3;
		protected System.Web.UI.WebControls.Label LB_myself;
		protected System.Web.UI.WebControls.Label LB_ExamID;
		protected System.Web.UI.WebControls.Label LB_armstype2;
		protected System.Web.UI.WebControls.Label LB_armstype1;
		protected System.Web.UI.WebControls.Label LB_secondschool;
		protected System.Web.UI.WebControls.Label LB_seconddepartment;
		protected System.Web.UI.WebControls.Label LB_secondgraduate;
		protected System.Web.UI.WebControls.Label LB_thirdschool;
		protected System.Web.UI.WebControls.Label LB_thirddepartment;
		protected System.Web.UI.WebControls.Label LB_thirdgraduate;
		protected System.Web.UI.WebControls.Label LB_thirdstarty;
		protected System.Web.UI.WebControls.Label LB_thirdclass;
		protected System.Web.UI.WebControls.Label LB_thirdlev;
		protected System.Web.UI.WebControls.Label LB_thirdstartm;
		protected System.Web.UI.WebControls.Label LB_thirdendy;
		protected System.Web.UI.WebControls.Label LB_thirdendm;
		protected NetTools.Encryption Ntools=new Encryption();
		protected System.Web.UI.WebControls.Button Button2;
		protected System.Web.UI.WebControls.Label LB_huexam1;
		protected System.Web.UI.WebControls.Label LB_huexam2;
		protected System.Web.UI.WebControls.Label LB_huexam3;
		protected System.Web.UI.WebControls.Label LB_titletype;
		protected System.Web.UI.WebControls.Label LB_willhigh;
		protected System.Web.UI.WebControls.Label LB_native_role;
		protected System.Web.UI.WebControls.Label LB_native;
		protected System.Web.UI.WebControls.Label LB_region;
		protected System.Web.UI.WebControls.Label LB_handicapnew;
		protected System.Web.UI.WebControls.Label LB_handicaplevelnew;
		protected System.Web.UI.WebControls.Label LB_handicapregionnew;
		protected System.Web.UI.WebControls.Label LB_handicap;
		protected System.Web.UI.WebControls.Label LB_handicaplevel;
		protected System.Web.UI.WebControls.Label LB_handicapregion;
		protected System.Web.UI.WebControls.Label LB_china;
		protected System.Web.UI.WebControls.Button Button3;
		protected System.Web.UI.WebControls.Button Button4;
		protected System.Web.UI.WebControls.Button Button6;
		protected System.Web.UI.WebControls.Button Button5;
		
		private TRTC.DB.Class.SysConfig myConfig = new TRTC.DB.Class.SysConfig();
	
		private void Page_Load(object sender, System.EventArgs e)
		{
//			string ExamID = Request.QueryString.Get("ExamID");
			
			string ExamID = "";

			if(Request["person_id"]==null || Request["job_title"]==null)
			{
			    return;
				//Response.Redirect("/workerdata/main.htm");

			}
			else
			{


				string person_id=Ntools.Encrypt(Request["person_id"].ToString().Trim());
				string title=Request["job_title"].ToString().Trim();
				
//				Response.Write(person_id);
//				Response.Write("<br>");
//				Response.Write(title);
//				return;

				//20110427增加寄送考生報名成功email
				string strSQL_Email="select mail from pass where send='N' and person_id=@person_id";
				TRTC.DB.Class.SqlConnDao DB_Email = new TRTC.DB.Class.SqlConnDao();
				DataSet dsEmail;
				DB_Email.AddSqlParameter("@person_id", person_id);
				dsEmail = DB_Email.SqlDataSet(strSQL_Email);
				string StrMailTo="";
				if (dsEmail.Tables[0].Rows.Count > 0)
				{
					StrMailTo=dsEmail.Tables[0].Rows[0]["mail"].ToString().Trim();
					try
					{
						Mail(StrMailTo);

						SqlCommand cmd=new SqlCommand("update pass set send='Y',sendtime=GETDATE() where send='N' and person_id=@person_id");
						cmd.Parameters.Add("@person_id", person_id);
						SqlConnection mySqlConn = new SqlConnection(myConfig.ConnStr);
						
						cmd.Connection=mySqlConn;
						cmd.Connection.Open();
						cmd.ExecuteNonQuery();
						cmd.Connection.Close();
					}
					catch (System.Exception ex)
					{
						return;
					}
				}


				
				try
				{
					string strSQL = string.Empty;
					TRTC.DB.Class.SqlConnDao DB = new TRTC.DB.Class.SqlConnDao();
					DataSet dsWork;

					strSQL = "select Top 1 job_title.*, work.* "+
						"from work,job_title where work.person_id=@person_id and title like @title and work.person_id=job_title.person_id Order By use_date Desc";

					DB.AddSqlParameter("@person_id", person_id);
					DB.AddSqlParameter("@title", title.Substring(0,3)+"%");
					dsWork = DB.SqlDataSet(strSQL);

					

					if (dsWork == null)
					{
						return;
					}
				
					if (dsWork.Tables[0].Rows.Count < 1)
					{
						return;
					}

					string strSQL_Job = string.Empty;
					TRTC.DB.Class.SqlConnDao DB2 = new TRTC.DB.Class.SqlConnDao();
					DataSet dsJob;
					strSQL_Job="SELECT  * FROM  job WHERE title LIKE @title";
					DB2.AddSqlParameter("@title", title.Substring(0,3)+"%");
					dsJob = DB2.SqlDataSet(strSQL_Job);

					if (dsJob == null || dsJob.Tables[0].Rows.Count < 1)
					{
						LB_titletype.Text="";
					}
					else
					{
						LB_titletype.Text=dsJob.Tables[0].Rows[0]["title_type"].ToString().Trim();
					}

					ExamID=dsWork.Tables[0].Rows[0]["pay_account"].ToString().Trim();
					LB_ExamID.Text=ExamID;

					if (ExamID != "")
					{
						int intID = Convert.ToInt32(ExamID);
						ExamID = title.Substring(0,3)+intID.ToString("000000");
				
						GenTable(Table1,ExamID);
						GenTable(Table2,ExamID);


						//報名表
						LB_name.Text=dsWork.Tables[0].Rows[0]["name"].ToString().Trim();
					  LB_name2.Text=dsWork.Tables[0].Rows[0]["name"].ToString().Trim();//自傳
					  LB_name3.Text=dsWork.Tables[0].Rows[0]["name"].ToString().Trim();//信封
						LB_title.Text=dsWork.Tables[0].Rows[0]["title"].ToString().Trim();
					  LB_title2.Text=dsWork.Tables[0].Rows[0]["title"].ToString().Trim();//自傳
					  LB_title3.Text=dsWork.Tables[0].Rows[0]["title"].ToString().Trim();//信封
						LB_sex.Text=dsWork.Tables[0].Rows[0]["sex"].ToString().Trim();
						LB_personid.Text=Ntools.Encrypt(dsWork.Tables[0].Rows[0]["person_id"].ToString().Trim());//特殊個資欄位解密
					  LB_personid2.Text=Ntools.Encrypt(dsWork.Tables[0].Rows[0]["person_id"].ToString().Trim());//特殊個資欄位解密//自傳
						LB_birthdayy.Text=Convert.ToString(Convert.ToInt32(dsWork.Tables[0].Rows[0]["birthday_y"])-1911);
						LB_birthdaym.Text=dsWork.Tables[0].Rows[0]["birthday_m"].ToString().Trim();
						LB_birthdayd.Text=dsWork.Tables[0].Rows[0]["birthday_d"].ToString().Trim();
						LB_permzip.Text=dsWork.Tables[0].Rows[0]["perm_zip"].ToString().Trim();
						LB_permadd.Text=Ntools.Encrypt(dsWork.Tables[0].Rows[0]["perm_add"].ToString().Trim());//特殊個資欄位解密
						LB_homezip.Text=dsWork.Tables[0].Rows[0]["home_zip"].ToString().Trim();
					  LB_homezip2.Text=dsWork.Tables[0].Rows[0]["home_zip"].ToString().Trim();//信封
						LB_homeadd.Text=Ntools.Encrypt(dsWork.Tables[0].Rows[0]["home_add"].ToString().Trim());//特殊個資欄位解密
					  LB_homeadd2.Text=Ntools.Encrypt(dsWork.Tables[0].Rows[0]["home_add"].ToString().Trim());//信封
						LB_permtel.Text=Ntools.Encrypt(dsWork.Tables[0].Rows[0]["perm_tel"].ToString().Trim());//特殊個資欄位解密
						LB_hometelday.Text=Ntools.Encrypt(dsWork.Tables[0].Rows[0]["home_tel_day"].ToString().Trim());//特殊個資欄位解密
						LB_hometelnight.Text=Ntools.Encrypt(dsWork.Tables[0].Rows[0]["home_tel_night"].ToString().Trim());//特殊個資欄位解密
						LB_mobile.Text=Ntools.Encrypt(dsWork.Tables[0].Rows[0]["mobile"].ToString().Trim());//特殊個資欄位解密
						LB_armstype.Text=dsWork.Tables[0].Rows[0]["arms_type"].ToString().Trim();
						LB_armstype1.Text=dsWork.Tables[0].Rows[0]["arms_type1"].ToString().Trim();
						LB_armstype2.Text=dsWork.Tables[0].Rows[0]["arms_type2"].ToString().Trim();
						LB_myself.Text=(dsWork.Tables[0].Rows[0]["AUTOBIOGRAPHY"].ToString().Trim()).Replace("\r\n", "<br>");
						LB_firstschool.Text=dsWork.Tables[0].Rows[0]["first_school"].ToString().Trim();
						LB_firstdepartment.Text=dsWork.Tables[0].Rows[0]["first_department"].ToString().Trim();
						LB_firstgraduate.Text=dsWork.Tables[0].Rows[0]["first_graduate"].ToString().Trim();
						LB_firststarty.Text=dsWork.Tables[0].Rows[0]["first_start_y"].ToString().Trim();
						LB_firststartm.Text=dsWork.Tables[0].Rows[0]["first_start_m"].ToString().Trim();
						LB_firstendy.Text=dsWork.Tables[0].Rows[0]["first_end_y"].ToString().Trim();
						LB_firstendm.Text=dsWork.Tables[0].Rows[0]["first_end_m"].ToString().Trim();
						LB_firstclass.Text=dsWork.Tables[0].Rows[0]["first_class"].ToString().Trim();
						LB_firstlev.Text=dsWork.Tables[0].Rows[0]["first_lev"].ToString().Trim();
						LB_huexam1.Text=dsWork.Tables[0].Rows[0]["huexam1"].ToString().Trim();
						LB_huexam2.Text=dsWork.Tables[0].Rows[0]["huexam2"].ToString().Trim();
						LB_huexam3.Text=dsWork.Tables[0].Rows[0]["huexam3"].ToString().Trim();
						LB_secondschool.Text=dsWork.Tables[0].Rows[0]["second_school"].ToString().Trim();
						LB_seconddepartment.Text=dsWork.Tables[0].Rows[0]["second_department"].ToString().Trim();
						LB_secondgraduate.Text=dsWork.Tables[0].Rows[0]["second_graduate"].ToString().Trim();
						LB_secondstarty.Text=dsWork.Tables[0].Rows[0]["second_start_y"].ToString().Trim();
						LB_secondstartm.Text=dsWork.Tables[0].Rows[0]["second_start_m"].ToString().Trim();
						LB_secondendy.Text=dsWork.Tables[0].Rows[0]["second_end_y"].ToString().Trim();
						LB_secondendm.Text=dsWork.Tables[0].Rows[0]["second_end_m"].ToString().Trim();
						LB_secondclass.Text=dsWork.Tables[0].Rows[0]["second_class"].ToString().Trim();
						LB_secondlev.Text=dsWork.Tables[0].Rows[0]["second_lev"].ToString().Trim();

						LB_thirdschool.Text=dsWork.Tables[0].Rows[0]["third_school"].ToString().Trim();
						LB_thirddepartment.Text=dsWork.Tables[0].Rows[0]["third_department"].ToString().Trim();
						LB_thirdgraduate.Text=dsWork.Tables[0].Rows[0]["third_graduate"].ToString().Trim();
						LB_thirdstarty.Text=dsWork.Tables[0].Rows[0]["third_start_y"].ToString().Trim();
						LB_thirdstartm.Text=dsWork.Tables[0].Rows[0]["third_start_m"].ToString().Trim();
						LB_thirdendy.Text=dsWork.Tables[0].Rows[0]["third_end_y"].ToString().Trim();
						LB_thirdendm.Text=dsWork.Tables[0].Rows[0]["third_end_m"].ToString().Trim();
						LB_thirdclass.Text=dsWork.Tables[0].Rows[0]["third_class"].ToString().Trim();
						LB_thirdlev.Text=dsWork.Tables[0].Rows[0]["third_lev"].ToString().Trim();

						LB_huexpname1.Text=dsWork.Tables[0].Rows[0]["huexp_name1"].ToString().Trim();
						LB_huexpserve1.Text=dsWork.Tables[0].Rows[0]["huexp_serve1"].ToString().Trim();
						LB_huexppay1.Text=dsWork.Tables[0].Rows[0]["huexp_pay1"].ToString().Trim();
						LB_huexpstart1y.Text=dsWork.Tables[0].Rows[0]["huexp_start1_y"].ToString().Trim();
						LB_huexpstart1m.Text=dsWork.Tables[0].Rows[0]["huexp_start1_m"].ToString().Trim();
						LB_huexpend1y.Text=dsWork.Tables[0].Rows[0]["huexp_end1_y"].ToString().Trim();
						LB_huexpend1m.Text=dsWork.Tables[0].Rows[0]["huexp_end1_m"].ToString().Trim();
						LB_huexpleave1.Text=dsWork.Tables[0].Rows[0]["huexp_leave1"].ToString().Trim();
						LB_huexpname2.Text=dsWork.Tables[0].Rows[0]["huexp_name2"].ToString().Trim();
						LB_huexpserve2.Text=dsWork.Tables[0].Rows[0]["huexp_serve2"].ToString().Trim();
						LB_huexppay2.Text=dsWork.Tables[0].Rows[0]["huexp_pay2"].ToString().Trim();
						LB_huexpstart2y.Text=dsWork.Tables[0].Rows[0]["huexp_start2_y"].ToString().Trim();
						LB_huexpstart2m.Text=dsWork.Tables[0].Rows[0]["huexp_start2_m"].ToString().Trim();
						LB_huexpend2y.Text=dsWork.Tables[0].Rows[0]["huexp_end2_y"].ToString().Trim();
						LB_huexpend2m.Text=dsWork.Tables[0].Rows[0]["huexp_end2_m"].ToString().Trim();
						LB_huexpleave2.Text=dsWork.Tables[0].Rows[0]["huexp_leave2"].ToString().Trim();

						LB_handicap.Text=dsWork.Tables[0].Rows[0]["handicap"].ToString().Trim();
						LB_handicaplevel.Text=dsWork.Tables[0].Rows[0]["handicap_level"].ToString().Trim();
						LB_handicapregion.Text=dsWork.Tables[0].Rows[0]["handicap_region"].ToString().Trim();
						LB_handicapnew.Text=dsWork.Tables[0].Rows[0]["handicapnew"].ToString().Trim();
						LB_handicaplevelnew.Text=dsWork.Tables[0].Rows[0]["handicapnew_level"].ToString().Trim();
						LB_handicapregionnew.Text=dsWork.Tables[0].Rows[0]["handicapnew_region"].ToString().Trim();

						LB_native_role.Text=dsWork.Tables[0].Rows[0]["native_role"].ToString().Trim();
						LB_native.Text=dsWork.Tables[0].Rows[0]["ABORIGINE"].ToString().Trim();
						LB_isgov.Text=dsWork.Tables[0].Rows[0]["isgov"].ToString().Trim();
						LB_region.Text=dsWork.Tables[0].Rows[0]["region"].ToString().Trim();
						LB_health.Text=dsWork.Tables[0].Rows[0]["health"].ToString().Trim();
						LB_will.Text=dsWork.Tables[0].Rows[0]["will"].ToString().Trim();
						LB_willhigh.Text=dsWork.Tables[0].Rows[0]["will_high"].ToString().Trim();
						
						LB_govstarty.Text=dsWork.Tables[0].Rows[0]["gov_start_y"].ToString().Trim();
						LB_govstartm.Text=dsWork.Tables[0].Rows[0]["gov_start_m"].ToString().Trim();
						LB_govendy.Text=dsWork.Tables[0].Rows[0]["gov_end_y"].ToString().Trim();
						LB_govendm.Text=dsWork.Tables[0].Rows[0]["gov_end_m"].ToString().Trim();
						LB_isretiremny.Text=dsWork.Tables[0].Rows[0]["isretiremny"].ToString().Trim();
						LB_china.Text=dsWork.Tables[0].Rows[0]["china"].ToString().Trim();
						
						//自傳
//						LB_personid2.Text=Ntools.Encrypt(dsWork.Tables[0].Rows[0]["person_id"].ToString().Trim());//特殊個資欄位解密
//						LB_name2.Text=dsWork.Tables[0].Rows[0]["name"].ToString().Trim();
//						LB_title2.Text=dsWork.Tables[0].Rows[0]["title"].ToString().Trim();
//						LB_myself.Text=(dsWork.Tables[0].Rows[0]["AUTOBIOGRAPHY"].ToString().Trim()).Replace("\r\n", "<br>");
//					
						//信封
//						LB_homezip2.Text=dsWork.Tables[0].Rows[0]["home_zip"].ToString().Trim();
//						LB_homeadd2.Text=Ntools.Encrypt(dsWork.Tables[0].Rows[0]["home_add"].ToString().Trim());
//						LB_name3.Text=dsWork.Tables[0].Rows[0]["name"].ToString().Trim();
//						LB_title3.Text=dsWork.Tables[0].Rows[0]["title"].ToString().Trim();
					}
					else
					{
						return;
					}

				}
				catch (System.Exception ex)
				{
					return;
				}

			}

		}

		#region Web Form 設計工具產生的程式碼
		override protected void OnInit(EventArgs e)
		{
			//
			// CODEGEN: 此為 ASP.NET Web Form 設計工具所需的呼叫。
			//
			InitializeComponent();
			base.OnInit(e);
		}
		
		/// <summary>
		/// 此為設計工具支援所必須的方法 - 請勿使用程式碼編輯器修改
		/// 這個方法的內容。
		/// </summary>
		private void InitializeComponent()
		{    
			this.Button3.Click += new System.EventHandler(this.Button3_Click);
			this.Button1.Click += new System.EventHandler(this.Button1_Click);
			this.Button4.Click += new System.EventHandler(this.Button4_Click);
			this.Button5.Click += new System.EventHandler(this.Button3_Click);
			this.Button6.Click += new System.EventHandler(this.Button1_Click);
			this.Button2.Click += new System.EventHandler(this.Button4_Click);
			this.Load += new System.EventHandler(this.Page_Load);

		}
		#endregion

		#region "產生Code39條碼圖形"
		private Bitmap GetCode39(string strSource)
		{
			int x = 5; //左邊界
			int y = 0; //上邊界
			int WidLength = 2; //粗BarCode長度
			int NarrowLength = 1; //細BarCode長度
			int BarCodeHeight = 24; //BarCode高度
			int intSourceLength = strSource.Length;
			string strEncode = "010010100"; //編碼字串 初值為 起始符號 *
 
			string AlphaBet = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ-. $/+%*"; //Code39的字母
 
			//Code39的各字母對應碼
			string[] Code39 = {
								  /**//* 0 */ "000110100", 
								  /**//* 1 */ "100100001", 
								  /**//* 2 */ "001100001", 
								  /**//* 3 */ "101100000",
								  /**//* 4 */ "000110001", 
								  /**//* 5 */ "100110000", 
								  /**//* 6 */ "001110000", 
								  /**//* 7 */ "000100101",
								  /**//* 8 */ "100100100", 
								  /**//* 9 */ "001100100", 
								  /**//* A */ "100001001", 
								  /**//* B */ "001001001",
								  /**//* C */ "101001000", 
								  /**//* D */ "000011001", 
								  /**//* E */ "100011000", 
								  /**//* F */ "001011000",
								  /**//* G */ "000001101", 
								  /**//* H */ "100001100", 
								  /**//* I */ "001001100", 
								  /**//* J */ "000011100",
								  /**//* K */ "100000011", 
								  /**//* L */ "001000011", 
								  /**//* M */ "101000010", 
								  /**//* N */ "000010011",
								  /**//* O */ "100010010", 
								  /**//* P */ "001010010", 
								  /**//* Q */ "000000111", 
								  /**//* R */ "100000110",
								  /**//* S */ "001000110", 
								  /**//* T */ "000010110", 
								  /**//* U */ "110000001", 
								  /**//* V */ "011000001",
								  /**//* W */ "111000000", 
								  /**//* X */ "010010001", 
								  /**//* Y */ "110010000", 
								  /**//* Z */ "011010000",
								  /**//* - */ "010000101", 
								  /**//* . */ "110000100", 
								  /**//*' '*/ "011000100",
								  /**//* $ */ "010101000",
								  /**//* / */ "010100010", 
								  /**//* + */ "010001010", 
								  /**//* % */ "000101010", 
								  /**//* * */ "010010100" 
							  };
 
 
			strSource = strSource.ToUpper();
 
			//實作圖片
			// 原始版本
			Bitmap objBitmap = new Bitmap(
				((WidLength * 3 + NarrowLength * 7) * (intSourceLength + 2)) + (x * 2), 
				BarCodeHeight + (y * 2));

			// 縮小版本
			//			Bitmap objBitmap = new Bitmap(
			//				((WidLength * 2 + NarrowLength * 5) * (intSourceLength + 2)) + (x * 2), 
			//				BarCodeHeight + (y * 2));
 
			Graphics objGraphics = Graphics.FromImage(objBitmap); //宣告GDI+繪圖介面
 
			//填上底色
			objGraphics.FillRectangle(Brushes.White, 0, 0, objBitmap.Width, objBitmap.Height);
 
			for (int i = 0; i < intSourceLength; i++) 
			{
				//檢查是否有非法字元
				if (AlphaBet.IndexOf(strSource[i]) == -1 || strSource[i] == '*') 
				{
					//objGraphics.DrawString("含有非法字元", SystemFonts.DefaultFont, Brushes.Red, x, y);
					return null;
				}
				//查表編碼
				strEncode = string.Format("{0}0{1}", strEncode, 
					Code39[AlphaBet.IndexOf(strSource[i])]);
			}
 
			strEncode = string.Format("{0}0010010100", strEncode); //補上結束符號 *
 
			int intEncodeLength = strEncode.Length; //編碼後長度
			int intBarWidth;
 
			for (int i = 0; i < intEncodeLength; i++) //依碼畫出Code39 BarCode
			{
				intBarWidth = strEncode[i] == '1' ? WidLength : NarrowLength;
				objGraphics.FillRectangle(i % 2 == 0 ? Brushes.Black : Brushes.White,
					x, y, intBarWidth , BarCodeHeight);
				x += intBarWidth;
			}
			return objBitmap; 
		} 
		#endregion

		#region "產生條碼的Table"
		private void GenTable(System.Web.UI.WebControls.Table tb,string examid)
		{
			string strFolderName = Server.MapPath("") + "\\Code39\\";

			//條碼
			TableRow myRow;
			TableCell myCell;
			System.Web.UI.WebControls.Image myImage;
			Bitmap myCode;

			myRow = new TableRow();
			myCell = new TableCell();
			myImage = new System.Web.UI.WebControls.Image();

			myCell.HorizontalAlign=HorizontalAlign.Center;
			if (!File.Exists(strFolderName + examid + ".bmp"))
			{
				myCode = GetCode39(examid);
				myCode.Save(strFolderName + examid + ".bmp");
			}
			myImage.ImageUrl = "Code39/" + examid + ".bmp";
			myCell.Controls.Add(myImage);
			myRow.Cells.Add(myCell);
			tb.Rows.Add(myRow);

			//文字
			myRow = new TableRow();
			myCell = new TableCell();
			myImage = new System.Web.UI.WebControls.Image();
			myCell.Text=examid;
			myCell.HorizontalAlign=HorizontalAlign.Center;
			myCell.Font.Size = System.Web.UI.WebControls.FontUnit.XSmall;
			myRow.Cells.Add(myCell);
			tb.Rows.Add(myRow);
		}
		#endregion

		private void Mail(string mailto)
		{
			string bodystring="<table>";
			bodystring+="<tr><td>1.歡迎您參加本公司新進人員甄試，目前已收到您的線上報名申請，請於報名截止日前依本公司招募新進人員作業說明完成繳費及將資格審查文件郵寄至本公司，以完成報名程序。</td></tr>";
			bodystring+="<tr><td>2.所繳交各種證件影本及資料，如有資格不符、偽造、變造及其他不實情事，以致喪失報名權利，請自行負責。</td></tr>";
			bodystring+="<tr><td>3.報名密碼係為提供日後查詢之用，請自行牢記，本公司不提供密碼查詢服務。</td></tr>";
			bodystring+="<tr><td>(本郵件由伺服器自動送信，請勿直接回信)</td></tr>";
			bodystring+="</table>";
				
			MailMessage m = new MailMessage();
			m.BodyFormat = MailFormat.Html;
			m.From = "臺北大眾捷運股份有限公司<manpower@mail.trtc.com.tw>";
			m.To = mailto;
			m.Body = bodystring;
			m.Subject = "臺北大眾捷運股份有限公司102年新進人員甄試線上報名完成通知";
			
			SmtpMail.SmtpServer = "mail.trtc.com.tw";
			SmtpMail.Send(m);
		}


		private void Button1_Click(object sender, System.EventArgs e)
		{
			//Response.Redirect("Print.aspx?ExamID="+LB_ExamID.Text.Trim());
			string pdfTemplate = @"c:\Temp\PDF\print.pdf";
			//string newFile = @"c:\Temp\PDF\completed_fw4.pdf";
			//ExamID = title.Substring(0,3)+intID.ToString("000000");
			string ExamID = int.Parse(LB_ExamID.Text).ToString("000000");




			int pay_account = Convert.ToInt32(ExamID);
			string ID4 = string.Empty;
			int pay_amount = Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["pay_amount"]); // 繳款金額
			string OrgCode = "21143"; // 委託單位代號(銀行給的代號，不可變動)
			string Title = string.Empty;//考生報名職類
			string Name = string.Empty;//考生姓名
			string DueDate = string.Empty; // 繳款期限
			//string PayCode = "63I"; //LEI 20130201將63I修改成6FA
			string PayCode = "6FA";
			// string PayCode = "639"; // 代收代號(銀行給的代號，不可變動)
			int[] aryAccountCheck = {3,7,1,3,7,1,3,7,1,3,7,1,3,7,1};
			int[] aryAmountCheck = {1,2,3,4,5,6,7,8};
			string ExamAccount = string.Empty ;
			int X1, X2, X3, X0;
			int intTemp, intPos;
			string PayAmount8 =pay_amount.ToString("00000000");
			string PayAmount9 =pay_amount.ToString("000000000");
			DateTime theDate;


			// 取得考生資料
			try
			{
				string strSQL = string.Empty;
				TRTC.DB.Class.SqlConnDao DB = new TRTC.DB.Class.SqlConnDao();
				DataSet dsWork;


				// strSQL = "Select job_title.person_id, job.dueday1 From job_title Join job on job_title.title=job.title " +
				// "Where job_title.pay_account = @ExamID";
				//繳費單增加考生報考職類及姓名
				strSQL = "SELECT job_title.person_id, work.name, job_title.title, job.dueday " +
					"FROM job_title INNER JOIN job ON job_title.title = job.title INNER JOIN work ON job_title.person_id = work.person_id "+
					"Where job_title.pay_account = @ExamID";


				DB.AddSqlParameter("@ExamID", pay_account);
				dsWork = DB.SqlDataSet(strSQL);
				if (dsWork == null)
				{
					return;
				}
				if (dsWork.Tables[0].Rows.Count < 1)
				{
					return;
				}


				Title=dsWork.Tables[0].Rows[0]["title"].ToString().Trim();
				Name=dsWork.Tables[0].Rows[0]["name"].ToString().Trim();
				ID4 = Ntools.Encrypt(dsWork.Tables[0].Rows[0]["person_id"].ToString()).Substring(6,4);
				ExamID = ExamID + ID4;
				theDate = Convert.ToDateTime(dsWork.Tables[0].Rows[0]["DueDay"]);
				DueDate = Convert.ToString(theDate.Year - 1911) + theDate.Month.ToString("00") + theDate.Day.ToString("00");
				ExamAccount = OrgCode + ExamID;
			}
			catch (System.Exception ex)
			{
				return;
			}


			// "產生繳款虛擬帳號"


			// 計算第一個權數X1
			X1 = 0;
			for (int i = 0; i < ExamAccount.Length; i++)
			{
				//X1 = X1 + (Convert.ToInt32(ExamAccount[i]) * aryAccountCheck[i]);
				intTemp = Convert.ToInt32(ExamAccount.Substring(i,1)) * aryAccountCheck[i];
				intTemp = Math.DivRem(intTemp, 10, out X0);
				X1 = X1 + X0;
			}
			intTemp = Math.DivRem(X1, 10, out X1);


			// 計算第二個權數X2
			X2 = 0;
			for (int i = 0; i < PayAmount8.Length ; i++)
			{
				intTemp = Convert.ToInt32(PayAmount8.Substring(i,1)) * aryAmountCheck[i];
				intTemp = Math.DivRem(intTemp, 10, out X0);
				X2 = X2 + X0;
			}
			intTemp = Math.DivRem(X2, 10, out X2);


			// 計算檢核碼X3
			intTemp = Math.DivRem(X1 + X2, 10, out X3);


			if (X3 == 0)
			{
				ExamAccount = ExamAccount + "0";
			}
			else
			{
				ExamAccount = ExamAccount + (10 - X3).ToString("0");
			}


			// "產生超商條碼資料"
			string Code1, Code2, Code3;
			//20110428民國百年
			//string DateString = DueDate.Substring(2,4);
			string DateString = DueDate.PadLeft(7,'0').Substring(3,4);
			string TempCode3 = string.Empty;
			int SumofOdd = 0; // 奇數位總和
			int SumofEven = 0; // 偶數位總合
			int Y1 = 0; // 第一碼檢核碼
			int Y2 = 0; // 第二碼檢核碼
			string CheckCode3;
			// Code1 = DueDate + PayCode;
			Code1 = DueDate.PadLeft(7,'0').Substring(1,6) + PayCode;
			Code2 = ExamAccount;
			TempCode3 = DateString + "00" + PayAmount9;
			// 計算第一段條碼
			for (int i =0; i < Code1.Length; i++)
			{
				intTemp = Math.DivRem(i+1, 2, out intPos);
				if (intPos == 1)//奇數位
				{
					//if(Code1.Substring(i,1)=="I")  
					if(Code1.Substring(i,1)=="A")
						//SumofOdd = SumofOdd + 9;
						SumofOdd = SumofOdd + 1;
					else
						SumofOdd = SumofOdd + Convert.ToInt32(Code1.Substring(i,1));
				}
				else//偶數位
				{
					if(Code1.Substring(i,1)=="F")
						//SumofEven = SumofEven + 9;
						SumofEven = SumofEven + 6;
					else
						SumofEven = SumofEven + Convert.ToInt32(Code1.Substring(i,1));
				}
			}


			// 計算第二段條碼
			for (int i =0; i < Code2.Length; i++)
			{
				intTemp = Math.DivRem(i+1, 2, out intPos);
				if (intPos == 1)
				{
					SumofOdd = SumofOdd + Convert.ToInt32(Code2.Substring(i,1));
				}
				else
				{
					SumofEven = SumofEven + Convert.ToInt32(Code2.Substring(i,1));
				}
			}
			// 計算第三段條碼
			for (int i =0; i < TempCode3.Length; i++)
			{
				intTemp = Math.DivRem(i+1, 2, out intPos);
				if (intPos == 1)
				{
					SumofOdd = SumofOdd + Convert.ToInt32(TempCode3.Substring(i,1));
				}
				else
				{
					SumofEven = SumofEven + Convert.ToInt32(TempCode3.Substring(i,1));
				}
			}


			// 產生檢核碼
			intTemp = Math.DivRem(SumofOdd, 11, out Y1);
			intTemp = Math.DivRem(SumofEven, 11,out Y2);


			switch (Y1)
			{
				case 0:
				{
					CheckCode3 = "A";
					break;
				}
				case 10:
				{
					CheckCode3 = "B";
					break;
				}
				default:
				{
					CheckCode3 = Y1.ToString("0");
					break;
				}
			}


			switch (Y2)
			{
				case 0:
				{
					CheckCode3 = CheckCode3 + "X";
					break;
				}
				case 10:
				{
					CheckCode3 =  CheckCode3 + "Y";
					break;
				}
				default:
				{
					CheckCode3 =  CheckCode3 + Y2.ToString("0");
					break;
				}
			}
			Code3 = DateString + CheckCode3 + PayAmount9;




			System.Web.UI.WebControls.Image myImage;
			Bitmap myCode;
			string strFolderName = Server.MapPath("") + "\\Code39\\";


			if (!File.Exists(strFolderName + Code1 + ".bmp"))
			{
				myCode = GetCode39(Code1);
				myCode.Save(strFolderName + Code1 + ".bmp");
			}








			if (!File.Exists(strFolderName + Code2 + ".bmp"))
			{
				myCode = GetCode39(Code2);
				myCode.Save(strFolderName + Code2 + ".bmp");
			}






			if (!File.Exists(strFolderName + Code3 + ".bmp"))
			{
				myCode = GetCode39(Code3);
				myCode.Save(strFolderName + Code3 + ".bmp");
			}








 
			PdfReader pdfReader = new PdfReader(pdfTemplate);
			MemoryStream memory=new MemoryStream();
			PdfStamper pdfStamper = new PdfStamper(pdfReader, memory);


			PdfContentByte content = pdfStamper.GetOverContent(1); 


			iTextSharp.text.Image image1 = iTextSharp.text.Image.GetInstance(new System.Uri(Server.MapPath("~/Code39/"+Code1+".bmp")));
			iTextSharp.text.Image image2 = iTextSharp.text.Image.GetInstance(new System.Uri(Server.MapPath("~/Code39/"+Code2+".bmp")));
			iTextSharp.text.Image image3 = iTextSharp.text.Image.GetInstance(new System.Uri(Server.MapPath("~/Code39/"+Code3+".bmp")));
			image3.SetAbsolutePosition(245,100);
			image3.ScalePercent(80.0f,80.0f); 
			content.AddImage(image3);


			image2.SetAbsolutePosition(245,150);
			image2.ScalePercent(80.0f,80.0f); 
			content.AddImage(image2);


			image1.SetAbsolutePosition(245,200);
			image1.ScalePercent(80.0f,80.0f); 
			content.AddImage(image1);




			AcroFields pdfFormFields = pdfStamper.AcroFields;
			BaseFont chinese=BaseFont.CreateFont(@"c:\windows\Fonts\kaiu.ttf",BaseFont.IDENTITY_H,BaseFont.EMBEDDED);
			//BaseFont bfChinese = BaseFont.createFont("STSong-Light", "UniGB-UCS2-H", BaseFont.NOT_EMBEDDED);
			iTextSharp.text.Font FontChinese = new iTextSharp.text.Font(chinese, 12, iTextSharp.text.Font.NORMAL);


			// "產生繳費單"




			pdfFormFields.SetFieldProperty("title", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("title", Title);  


			pdfFormFields.SetFieldProperty("name", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("name", Name);  
			pdfFormFields.SetFieldProperty("duedate", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("duedate",ConvertToROCDate(DueDate));  
			pdfFormFields.SetFieldProperty("account", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("account",Code2);  
			pdfFormFields.SetFieldProperty("amount", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("amount",pay_amount.ToString("n0"));  


			pdfFormFields.SetFieldProperty("code1", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("code1", Code1);  


			pdfFormFields.SetFieldProperty("code2", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("code2", Code2);  


			pdfFormFields.SetFieldProperty("code3", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("code3", Code3);  




			pdfStamper.FormFlattening = false;
 
			// close the pdf
			pdfStamper.Close();
			memory.Flush();
			memory.Close();
			byte[] pdfByte = memory.ToArray();


			MemoryStream ms = new MemoryStream(pdfByte);
			Response.ContentType = "application/pdf";
			Response.AddHeader("content-disposition", "attachment;filename=labtest.pdf");
			Response.Buffer = true;
			Response.Clear();
			ms.WriteTo(Response.OutputStream);
			//Response.OutputStream.Write(ms.GetBuffer(), 0, ms.GetBuffer().Length);
			Response.OutputStream.Flush();
			Response.End();
		}
		private string ConvertToROCDate(string InputDate)
		{
			string OutputDate = string.Empty;


			//20110428民國百年
			InputDate=InputDate.PadLeft(7,'0');
			// OutputDate = InputDate.Substring(0,2) + "年" + InputDate.Substring(2,2) + "月" + InputDate.Substring(4,2) + "日";
			OutputDate = InputDate.Substring(0,3) + "年" + InputDate.Substring(3,2) + "月" + InputDate.Substring(5,2) + "日";
			return OutputDate;
		}


		private void Button3_Click(object sender, System.EventArgs e)
		{
			string pdfTemplate = @"c:\Temp\PDF\temp23441.pdf";
			//string newFile = @"c:\Temp\PDF\completed_fw4.pdf";
 
			PdfReader pdfReader = new PdfReader(pdfTemplate);
			MemoryStream memory=new MemoryStream();
			PdfStamper pdfStamper = new PdfStamper(pdfReader, memory);
			pdfStamper.SetEncryption(true,"pass","pass2",PdfWriter.AllowScreenReaders );


			PdfContentByte content = pdfStamper.GetOverContent(1);
			string ExamID =LB_ExamID.Text;


			string title=Request["job_title"].ToString().Trim();
			int intID = Convert.ToInt32(ExamID);
			ExamID = title.Substring(0,3)+intID.ToString("000000");


			iTextSharp.text.Image image = iTextSharp.text.Image.GetInstance(new System.Uri(Server.MapPath("~/Code39/"+ExamID+".bmp")));
			image.SetAbsolutePosition(440,750);
			image.ScalePercent(60.0f,60.0f); 
			content.AddImage(image);
			content = pdfStamper.GetOverContent(5);
			image.SetAbsolutePosition(440,720);
			image.ScalePercent(60.0f,60.0f); 
			content.AddImage(image);




			AcroFields pdfFormFields = pdfStamper.AcroFields;
			BaseFont chinese=BaseFont.CreateFont(@"c:\windows\Fonts\kaiu.ttf",BaseFont.IDENTITY_H,BaseFont.EMBEDDED);
			//BaseFont bfChinese = BaseFont.createFont("STSong-Light", "UniGB-UCS2-H", BaseFont.NOT_EMBEDDED);
			iTextSharp.text.Font FontChinese = new iTextSharp.text.Font(chinese, 12, iTextSharp.text.Font.NORMAL);




			pdfFormFields.SetFieldProperty("barcode", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("barcode",ExamID);  


			pdfFormFields.SetFieldProperty("name", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("name",LB_name.Text);  


			pdfFormFields.SetFieldProperty("id", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("id",LB_personid.Text);  


			pdfFormFields.SetFieldProperty("sex", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("sex",LB_sex.Text);  


			pdfFormFields.SetFieldProperty("type", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("type",LB_titletype.Text+LB_title.Text);  


			pdfFormFields.SetFieldProperty("birthday", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("birthday","民國"+LB_birthdayy.Text+"年"+LB_birthdaym.Text+"月"+LB_birthdayd.Text+"日");   


			pdfFormFields.SetFieldProperty("permaddr", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("permaddr",LB_permzip.Text+LB_permadd.Text);  


			pdfFormFields.SetFieldProperty("commaddr", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("commaddr",LB_homezip.Text+LB_homeadd.Text);  


			pdfFormFields.SetFieldProperty("permtel", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("permtel",LB_permtel.Text);  


			//


			pdfFormFields.SetFieldProperty("commtel", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("commtel"," (日):"+LB_hometelday.Text+" (夜):"+LB_hometelnight.Text);  


			pdfFormFields.SetFieldProperty("mobiletel", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("mobiletel",LB_mobile.Text); 
 
			pdfFormFields.SetFieldProperty("armytype", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("armytype",LB_armstype.Text+LB_armstype1.Text+LB_armstype2.Text);
			/////
			///
			pdfFormFields.SetFieldProperty("schoolname1", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schoolname1",LB_firstschool.Text);  


			pdfFormFields.SetFieldProperty("schooldeptdept1", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schooldeptdept1",LB_firstdepartment.Text); 
 
			pdfFormFields.SetFieldProperty("schoolgrad1", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schoolgrad1",LB_firstgraduate.Text);  


			pdfFormFields.SetFieldProperty("schooldur1", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schooldur1","西元"+LB_firststarty.Text+ "年"+LB_firststartm.Text+ "月至"+LB_firstendy.Text+ "年"+LB_firstendm.Text+ "月");  


			pdfFormFields.SetFieldProperty("schoolnight1", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schoolnight1",LB_firstclass.Text);  


			pdfFormFields.SetFieldProperty("schooldegree1", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schooldegree1",LB_firstlev.Text);  

			////
			///
			pdfFormFields.SetFieldProperty("schoolname2", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schoolname2",LB_secondschool.Text);  


			pdfFormFields.SetFieldProperty("schooldeptdept2", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schooldeptdept2",LB_seconddepartment.Text); 
 
			pdfFormFields.SetFieldProperty("schoolgrad2", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schoolgrad2",LB_secondgraduate.Text);  


			pdfFormFields.SetFieldProperty("schooldur2", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schooldur2","西元"+LB_secondstarty.Text+ "年"+LB_secondstartm.Text+ "月至"+LB_secondendy.Text+ "年"+LB_secondendm.Text+ "月");  


			pdfFormFields.SetFieldProperty("schoolnight2", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schoolnight2",LB_secondclass.Text);  


			pdfFormFields.SetFieldProperty("schooldegree2", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schooldegree2",LB_secondlev.Text);  


			////
			pdfFormFields.SetFieldProperty("schoolname3", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schoolname3",LB_thirdschool.Text);  


			pdfFormFields.SetFieldProperty("schooldeptdept3", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schooldeptdept3",LB_thirddepartment.Text); 
 
			pdfFormFields.SetFieldProperty("schoolgrad3", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schoolgrad3",LB_thirdgraduate.Text);  


			pdfFormFields.SetFieldProperty("schooldur3", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schooldur3","西元"+LB_thirdstarty.Text+ "年"+LB_thirdstartm.Text+ "月至"+LB_thirdendy.Text+ "年"+LB_thirdendm.Text+ "月");  


			pdfFormFields.SetFieldProperty("schoolnight3", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schoolnight3",LB_thirdclass.Text);  


			pdfFormFields.SetFieldProperty("schooldegree3", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schooldegree3",LB_thirdlev.Text);  
			//




			pdfFormFields.SetFieldProperty("jobname1", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("jobname1",LB_huexpname1.Text);  


			pdfFormFields.SetFieldProperty("jobtitle1", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("jobtitle1",LB_huexpserve1.Text);  


			pdfFormFields.SetFieldProperty("jobquit1", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("jobquit1",LB_huexpleave1.Text);  


			pdfFormFields.SetFieldProperty("jobsal1", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("jobsal1",LB_huexppay1.Text);  


			pdfFormFields.SetFieldProperty("jobdur1", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("jobdur1",LB_huexpstart1y.Text+"年"+LB_huexpstart1m.Text+"月至"+LB_huexpend1y.Text+"年"+LB_huexpend1m.Text+"月");  


			//
			pdfFormFields.SetFieldProperty("jobname2", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("jobname2",LB_huexpname2.Text);  


			pdfFormFields.SetFieldProperty("jobtitle2", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("jobtitle2",LB_huexpserve2.Text);  


			pdfFormFields.SetFieldProperty("jobquit2", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("jobquit2",LB_huexpleave2.Text);  


			pdfFormFields.SetFieldProperty("jobsal2", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("jobsal2",LB_huexppay2.Text);  


			pdfFormFields.SetFieldProperty("jobdur2", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("jobdur2",LB_huexpstart2y.Text+"年"+LB_huexpstart2m.Text+"月至"+LB_huexpend2y.Text+"年"+LB_huexpend2m.Text+"月");  




			pdfFormFields.SetFieldProperty("lincQ", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("lincQ",LB_huexam1.Text);  
			pdfFormFields.SetFieldProperty("lincQ1", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("lincQ1",LB_huexam2.Text);  
			pdfFormFields.SetFieldProperty("lincQ2", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("lincQ2",LB_huexam3.Text);  


			pdfFormFields.SetFieldProperty("disableQ", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("disableQ",LB_handicap.Text+LB_handicaplevel.Text+LB_handicapregion.Text);  


			pdfFormFields.SetFieldProperty("disableQnew", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("disableQnew",LB_handicapnew.Text+" "+LB_handicaplevelnew.Text+" "+LB_handicapregionnew.Text);  

			pdfFormFields.SetFieldProperty("sickQ", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("sickQ",LB_health.Text);  
			

			pdfFormFields.SetFieldProperty("nativeQ", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("nativeQ",LB_native_role.Text+LB_native.Text+LB_region.Text);  
			
		pdfFormFields.SetFieldProperty("shiftQ", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("shiftQ",LB_will.Text);  

			pdfFormFields.SetFieldProperty("govsy", "textfont",FontChinese.BaseFont,null);
			
				pdfFormFields.SetField("govsy",LB_isgov.Text+"任職期間"+"民國"+LB_govstarty.Text+"年"+LB_govstartm.Text+"月至"+LB_govendy.Text+"年"+LB_govendm.Text+"月");  
			
			pdfFormFields.SetFieldProperty("mainland", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("mainland",LB_china.Text);  
			
			pdfFormFields.SetFieldProperty("monthyPayQ", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("monthyPayQ",LB_isretiremny.Text);

			pdfFormFields.SetFieldProperty("highQ", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("highQ",LB_willhigh.Text);  
			pdfFormFields.SetFieldProperty("id1", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("id1",LB_personid.Text);  
			pdfFormFields.SetFieldProperty("bio", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("bio",LB_myself.Text.Replace("<br>","\n"));  
			pdfFormFields.SetFieldProperty("name1", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("name1",LB_name.Text);  


			pdfFormFields.SetFieldProperty("type1", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("type1",LB_titletype.Text+LB_title.Text); 
 
			// report by reading values from completed PDF
			//string sTmp = "W-4 Completed for " + pdfFormFields.GetField("f1_09(0)") + " " + pdfFormFields.GetField("f1_10(0)");
			//MessageBox.Show("test", "Finished");
 
			// flatten the form to remove editting options, set it to false
			// to leave the form open to subsequent manual edits
			pdfStamper.FormFlattening = false;
			
 
			// close the pdf
			pdfStamper.Close();
			memory.Flush();
			memory.Close();
			byte[] pdfByte = memory.ToArray();
 
			MemoryStream ms = new MemoryStream(pdfByte);
			Response.ContentType = "application/pdf";
			Response.AddHeader("content-disposition", "attachment;filename=labtest.pdf");
			Response.Buffer = true;
			Response.Clear();
			ms.WriteTo(Response.OutputStream);
			//Response.OutputStream.Write(ms.GetBuffer(), 0, ms.GetBuffer().Length);
			Response.OutputStream.Flush();
			Response.End();
		}

		private void Button4_Click(object sender, System.EventArgs e)
		{
			Response.Redirect("Print.aspx?ExamID="+LB_ExamID.Text.Trim());
		}

		private void Button5_Click(object sender, System.EventArgs e)
		{
			string pdfTemplate = @"c:\Temp\PDF\temp23441.pdf";
			//string newFile = @"c:\Temp\PDF\completed_fw4.pdf";
 
			PdfReader pdfReader = new PdfReader(pdfTemplate);
			MemoryStream memory=new MemoryStream();
			PdfStamper pdfStamper = new PdfStamper(pdfReader, memory);


			PdfContentByte content = pdfStamper.GetOverContent(1);
			string ExamID =LB_ExamID.Text;


			string title=Request["job_title"].ToString().Trim();
			int intID = Convert.ToInt32(ExamID);
			ExamID = title.Substring(0,3)+intID.ToString("000000");


			iTextSharp.text.Image image = iTextSharp.text.Image.GetInstance(new System.Uri(Server.MapPath("~/Code39/"+ExamID+".bmp")));
			image.SetAbsolutePosition(440,750);
			image.ScalePercent(60.0f,60.0f); 
			content.AddImage(image);
			content = pdfStamper.GetOverContent(5);
			image.SetAbsolutePosition(440,720);
			image.ScalePercent(60.0f,60.0f); 
			content.AddImage(image);




			AcroFields pdfFormFields = pdfStamper.AcroFields;
			BaseFont chinese=BaseFont.CreateFont(@"c:\windows\Fonts\kaiu.ttf",BaseFont.IDENTITY_H,BaseFont.EMBEDDED);
			//BaseFont bfChinese = BaseFont.createFont("STSong-Light", "UniGB-UCS2-H", BaseFont.NOT_EMBEDDED);
			iTextSharp.text.Font FontChinese = new iTextSharp.text.Font(chinese, 12, iTextSharp.text.Font.NORMAL);




			pdfFormFields.SetFieldProperty("barcode", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("barcode",ExamID);  


			pdfFormFields.SetFieldProperty("name", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("name",LB_name.Text);  


			pdfFormFields.SetFieldProperty("id", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("id",LB_personid.Text);  


			pdfFormFields.SetFieldProperty("sex", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("sex",LB_sex.Text);  


			pdfFormFields.SetFieldProperty("type", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("type",LB_titletype.Text+LB_title.Text);  


			pdfFormFields.SetFieldProperty("birthday", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("birthday","民國"+LB_birthdayy.Text+"年"+LB_birthdaym.Text+"月"+LB_birthdayd.Text+"日");   


			pdfFormFields.SetFieldProperty("permaddr", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("permaddr",LB_permzip.Text+LB_permadd.Text);  


			pdfFormFields.SetFieldProperty("commaddr", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("commaddr",LB_homezip.Text+LB_homeadd.Text);  


			pdfFormFields.SetFieldProperty("permtel", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("permtel",LB_permtel.Text);  


			//


			pdfFormFields.SetFieldProperty("commtel", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("commtel"," (日):"+LB_hometelday.Text+" (夜):"+LB_hometelnight.Text);  


			pdfFormFields.SetFieldProperty("mobiletel", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("mobiletel",LB_mobile.Text); 
 
			pdfFormFields.SetFieldProperty("armytype", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("armytype",LB_armstype.Text+LB_armstype1.Text+LB_armstype2.Text);
			/////
			///
			pdfFormFields.SetFieldProperty("schoolname1", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schoolname1",LB_firstschool.Text);  


			pdfFormFields.SetFieldProperty("schooldeptdept1", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schooldeptdept1",LB_firstdepartment.Text); 
 
			pdfFormFields.SetFieldProperty("schoolgrad1", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schoolgrad1",LB_firstgraduate.Text);  


			pdfFormFields.SetFieldProperty("schooldur1", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schooldur1","西元"+LB_firststarty.Text+ "年"+LB_firststartm.Text+ "月至"+LB_firstendy.Text+ "年"+LB_firstendm.Text+ "月");  


			pdfFormFields.SetFieldProperty("schoolnight1", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schoolnight1",LB_firstclass.Text);  


			pdfFormFields.SetFieldProperty("schooldegree1", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schooldegree1",LB_firstlev.Text+LB_armstype1.Text+LB_armstype2.Text);  
			////
			///
			pdfFormFields.SetFieldProperty("schoolname2", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schoolname2",LB_secondschool.Text);  


			pdfFormFields.SetFieldProperty("schooldeptdept2", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schooldeptdept2",LB_seconddepartment.Text); 
 
			pdfFormFields.SetFieldProperty("schoolgrad2", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schoolgrad2",LB_secondgraduate.Text);  


			pdfFormFields.SetFieldProperty("schooldur2", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schooldur2","西元"+LB_secondstarty.Text+ "年"+LB_secondstartm.Text+ "月至"+LB_secondendy.Text+ "年"+LB_secondendm.Text+ "月");  


			pdfFormFields.SetFieldProperty("schoolnight2", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schoolnight2",LB_secondclass.Text+LB_armstype1.Text+LB_armstype2.Text);  


			pdfFormFields.SetFieldProperty("schooldegree2", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schooldegree2",LB_secondlev.Text+LB_armstype1.Text+LB_armstype2.Text);  


			////
			pdfFormFields.SetFieldProperty("schoolname3", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schoolname3",LB_thirdschool.Text);  


			pdfFormFields.SetFieldProperty("schooldeptdept3", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schooldeptdept3",LB_thirddepartment.Text); 
 
			pdfFormFields.SetFieldProperty("schoolgrad3", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schoolgrad3",LB_thirdgraduate.Text);  


			pdfFormFields.SetFieldProperty("schooldur3", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schooldur3","西元"+LB_thirdstarty.Text+ "年"+LB_thirdstartm.Text+ "月至"+LB_thirdendy.Text+ "年"+LB_thirdendm.Text+ "月");  


			pdfFormFields.SetFieldProperty("schoolnight3", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schoolnight3",LB_thirdclass.Text+LB_armstype1.Text+LB_armstype2.Text);  


			pdfFormFields.SetFieldProperty("schooldegree3", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("schooldegree3",LB_thirdlev.Text+LB_armstype1.Text+LB_armstype2.Text);  
			//




			pdfFormFields.SetFieldProperty("jobname1", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("jobname1",LB_huexpname1.Text);  


			pdfFormFields.SetFieldProperty("jobtitle", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("jobtitle",LB_huexpserve1.Text);  


			pdfFormFields.SetFieldProperty("jobquit1", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("jobquit1",LB_huexpleave1.Text);  


			pdfFormFields.SetFieldProperty("jobsal1", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("jobsal1",LB_huexppay1.Text);  


			pdfFormFields.SetFieldProperty("jobdur1", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("jobdur1",LB_huexpstart1y.Text+"年"+LB_huexpstart1m.Text+"月至"+LB_huexpend1y.Text+"年"+LB_huexpend1m.Text+"月");  


			//
			pdfFormFields.SetFieldProperty("jobname2", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("jobname2",LB_huexpname2.Text);  


			pdfFormFields.SetFieldProperty("jobtitle#1", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("jobtitle#1",LB_huexpserve2.Text);  


			pdfFormFields.SetFieldProperty("jobquit2", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("jobquit2",LB_huexpleave2.Text);  


			pdfFormFields.SetFieldProperty("jobsal2", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("jobsal2",LB_huexppay2.Text);  


			pdfFormFields.SetFieldProperty("jobdur2", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("jobdur2",LB_huexpstart2y.Text+"年"+LB_huexpstart2m.Text+"月至"+LB_huexpend2y.Text+"年"+LB_huexpend2m.Text+"月");  




			pdfFormFields.SetFieldProperty("lincQ", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("lincQ",LB_huexam1.Text);  
			pdfFormFields.SetFieldProperty("lincQ1", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("lincQ1",LB_huexam2.Text);  
			pdfFormFields.SetFieldProperty("lincQ2", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("lincQ2",LB_huexam3.Text);  


			pdfFormFields.SetFieldProperty("disableQ", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("disableQ",LB_handicap.Text+LB_handicaplevel.Text+LB_handicapregion.Text);  


			pdfFormFields.SetFieldProperty("disableQnew", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("disableQnew",LB_handicapnew.Text+" "+LB_handicaplevelnew.Text+" "+LB_handicapregionnew.Text);  

			pdfFormFields.SetFieldProperty("sickQ", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("sickQ",LB_health.Text);  
			

			pdfFormFields.SetFieldProperty("nativeQ", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("nativeQ","");  
			
			pdfFormFields.SetFieldProperty("shiftQ", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("shiftQ",LB_will.Text);  

			pdfFormFields.SetFieldProperty("govsy", "textfont",FontChinese.BaseFont,null);
			
			pdfFormFields.SetField("govsy",LB_isgov.Text+"任職期間"+"民國"+LB_govstarty.Text+"年"+LB_govstartm.Text+"月至"+LB_govendy.Text+"年"+LB_govendm.Text+"月");  
			
			pdfFormFields.SetFieldProperty("mainland", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("mainland",LB_china.Text);  
			
			pdfFormFields.SetFieldProperty("monthpayQ", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("monthpayQ",LB_isretiremny.Text);  
			pdfFormFields.SetFieldProperty("highQ", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("highQ",LB_willhigh.Text);  
			pdfFormFields.SetFieldProperty("id1", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("id1",LB_personid.Text);  
			pdfFormFields.SetFieldProperty("bio", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("bio",LB_myself.Text);  
			pdfFormFields.SetFieldProperty("name1", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("name1",LB_name.Text);  


			pdfFormFields.SetFieldProperty("type1", "textfont",FontChinese.BaseFont,null);
			pdfFormFields.SetField("type1",LB_titletype.Text+LB_title.Text); 
 
			// report by reading values from completed PDF
			//string sTmp = "W-4 Completed for " + pdfFormFields.GetField("f1_09(0)") + " " + pdfFormFields.GetField("f1_10(0)");
			//MessageBox.Show("test", "Finished");
 
			// flatten the form to remove editting options, set it to false
			// to leave the form open to subsequent manual edits
			pdfStamper.SetEncryption(true,"password","password1",PdfWriter.ALLOW_PRINTING);
            
			pdfStamper.FormFlattening = false;

			// close the pdf
			pdfStamper.Close();
			memory.Flush();
			memory.Close();
			byte[] pdfByte = memory.ToArray();


			MemoryStream ms = new MemoryStream(pdfByte);
			Response.ContentType = "application/pdf";
			Response.AddHeader("content-disposition", "attachment;filename=labtest.pdf");
			Response.Buffer = true;
			Response.Clear();
			ms.WriteTo(Response.OutputStream);
			Response.OutputStream.Write(ms.GetBuffer(), 0, ms.GetBuffer().Length);
			Response.OutputStream.Flush();
			Response.End();
		}



	}
}
