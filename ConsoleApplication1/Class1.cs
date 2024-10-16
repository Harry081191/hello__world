using System;
using System.IO;
using System.Data;
using System.Net.Mail;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Collections.Generic;
using System.Text;
using System.Data.OleDb;
using System.Net.Mime;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace ConsoleApplication1
{
    /// <summary>
    /// Class1 的摘要描述。
    /// </summary>
    class Class1
    {
        static DataTable maillist = new DataTable();
        static string connStr = "server=hnamgt.trtc.com.tw; database=HUDB; uid=huadmin; pwd=Db!sA@mail.trtc.com.tw@2006;";
        static string mailFrom;
        static string ccMail1 = "yuan1246@gmail.com";      
        static string ccMail2 = "e27216@metro.taipei";
        static string displayName;
        static string mailPassword;
        static string isTest = "Y";
        static string testEmpID;
        static string addFile;
        static string addFileName;
        static string addImage;
        static string addImageName;

        static string senddate = "6";

        /// <summary>
        /// 應用程式的主進入點。
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {

            string filename;
            if (args == null)
            {
                args = new string[5];
          
            }
          
            {
                #region -- 指定送信(只能讀取資料庫) --
                /*Console.WriteLine("是否為測試信或指定送信(Y/N) : ");
                isTest = Console.ReadLine();
                Console.WriteLine("是否為測試信或指定送信(Y/N) : " + isTest);
                if (isTest != "Y" && isTest != "N")
                {
                    isTest = "Y";
                }

                if (isTest == "Y")
                {
                    Console.WriteLine("請輸入指定員編(請填六碼數字，若為多人請用逗點(,)隔開) : ");
                    testEmpID = Console.ReadLine();
                    Console.WriteLine("指定員編 : " + testEmpID);
                }*/
                
                #endregion

                Console.WriteLine("寄件者中文名稱 : ");
                displayName = Console.ReadLine();
                Console.WriteLine("寄件者中文名稱 : " + displayName);

                Console.WriteLine("寄件者信箱 : ");
                mailFrom = Console.ReadLine();
                Console.WriteLine("寄件者信箱 : " + mailFrom);

                Console.WriteLine("寄件者密碼 : ");
                mailPassword = Console.ReadLine();
                Console.WriteLine("寄件者密碼 : " + mailPassword);

                Console.WriteLine("請輸入主旨 : ");
                filename = Console.ReadLine();
                Console.WriteLine("主旨 : " + filename);

                Console.WriteLine("是否貼上圖片(Y/N) : ");
                addImage = Console.ReadLine();
                Console.WriteLine("貼上圖片 : " + addImage);
                if (addImage != "Y" && addImage != "N")
                {
                    addImage = "N";
                }
                if (addImage == "Y")
                {
                    Console.WriteLine("請輸入圖片名稱 : ");
                    addImageName = Console.ReadLine();
                    Console.WriteLine("圖片名稱 : " + addImageName);
                }

                Console.WriteLine("是否夾帶附件(Y/N) : ");
                addFile = Console.ReadLine();
                Console.WriteLine("夾帶附件 : " + addFile);
                if (addFile != "Y" && addFile != "N")
                {
                    addFile = "N";
                }
                if (addFile == "Y")
                {
                    Console.WriteLine("請輸入附檔名稱 : ");
                    addFileName = Console.ReadLine();
                    Console.WriteLine("附件名稱 : " + addFileName);
                }

                maillist = getMailList();

                try
                {
                    #region -- 依照名單寄送 --
                    for (int i = 0; i < maillist.Rows.Count; i++)
                    {
                        HtmlWithAttachment(maillist.Rows[i][0].ToString(), maillist.Rows[i][2].ToString(), mailFrom, maillist.Rows[i][1].ToString(), filename);
                        Console.WriteLine("send mail to :" + maillist.Rows[i][0].ToString() + ", " + maillist.Rows[i][1].ToString());
                        System.Threading.Thread.Sleep(3000);
                    } 
                    #endregion
                        
                    #region -- 原始寄信功能(須依預定清單寄送) --
                    //using (StreamReader sr = new StreamReader(filename, System.Text.Encoding.UTF8))
                    //{
                    //    string line;


                    //    while ((line = sr.ReadLine()) != null)
                    //    {
                    //        string[] t = line.Split(';');

                    //        //if (t[1].Equals("23441") || t[1].Equals("24251") || t[1].Equals("24596") )
                    //        if (true)
                    //        {

                    //            //sendMail(t[2] + " " + t[3], t[1], t[5], t[4], t[8] + "\n" + t[9] + "薪點", t[6].Trim() + "\n" + t[7], t[10] + "\n" + t[11] + "薪點", t[0], t[12] + "分 ", t[13] + "等", t[14], t[15]);


                    //            //測試用寄信程式
                    //            /*
                    //            sendMail(t[2] + " " + t[3], t[1], t[5], t[4], t[8] + "\n" + t[9] + "薪點", t[6].Trim() + "\n" + t[7], t[10] + "\n" + t[11] + "薪點", t[0], t[12] + "分 ", t[13] + "等", t[14], "k62350poso");
                    //             * */
                    //            Console.WriteLine("send mail to :" + t[2]);
                    //            System.Threading.Thread.Sleep(500);
                    //        }
                    //    }
                    //} 
                    #endregion
                }
                catch (Exception e)
                {
                    Console.WriteLine("The file could not be read:");
                    Console.WriteLine(e.Message);
                }
            }
            Console.WriteLine("send mail end");
            Console.ReadKey();
        }

        static DataTable getMailList()
        {
            #region -- 讀取資料庫 --
            //DataSet t = new DataSet();
            //修改email取得條件，若無指定email則取公司email
            /*string strCom = "SELECT A.[EMP_ID] ,A.[OFFICIAL_EMAIL_ADDR] AS [EMAIL_ADDR] ,A.NAME FROM [HU].[dbo].[HUDATA] A LEFT JOIN [HU].[dbo].[HUBASIC] B ON B.EMP_ID = A.EMP_ID WHERE ISNULL(B.QUIT_DATE,'') = ''";
            
            if(isTest == "Y")
            {
                string[] t = testEmpID.Split(',');
                strCom += " AND A.EMP_ID IN(";
                for (int i = 0; i < t.Length;i++ )
                {
                    if (i == t.Length - 1)
                    {
                        strCom += "'" + t[i] + "')";
                    }
                    else
                    {
                        strCom += "'" + t[i] + "',";
                    }
                }
            }
            SqlConnection sqlCon = new SqlConnection(connStr);
            SqlDataAdapter sqlDA = new SqlDataAdapter(strCom, sqlCon);
            DataTable dtResult = new DataTable();*/
            
            #endregion

            #region -- 讀取EXCEL --
            string tableName = "[Sheet1$]";//在頁簽名稱後加$，再用中括號[]包起來
            string sql = "select * from " + tableName;//SQL查詢
            string filepath = "./maillist.xlsx";
            DataTable dtResult = new DataTable();  
            #endregion

            try
            {
                dtResult = GetExcelDataTable(filepath);
            }
            catch (Exception e)
            {
                Console.WriteLine("取得mail清單失敗。", true);
                throw e;
            }

            #region -- HashTable寫法 --
            //DataRow dr;
            //ArrayList al = null;
            //String id = null;//員工編號
            //if (!dtResult.Rows.Count.Equals(0))
            //{
            //    for (int i = 0; i < dtResult.Rows.Count; i++)
            //    {
            //        dr = dtResult.Rows[i];

            //        //如果為不同員工則產生新ArrayList儲存Email

            //        t[dr["emp_id"].ToString().Trim()] = dr["EMAIL_ADDR"].ToString().Trim();
            //        Console.WriteLine("mail:" + dr["emp_id"].ToString().Trim() + "," + dr["EMAIL_ADDR"].ToString().Trim(), true);




            //    }
            //} 
            #endregion

            return dtResult;
        }

        private static DataTable GetExcelDataTable(string filePath)
        {
            DataTable dt = new DataTable();

            using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                IWorkbook workbook;
                if (filePath.EndsWith(".xlsx"))
                {
                    workbook = new XSSFWorkbook(fs);
                }
                else
                {
                    workbook = new HSSFWorkbook(fs);
                }

                ISheet sheet = workbook.GetSheetAt(0);

                //建立表頭
                IRow headerRow = sheet.GetRow(0);
                for (int i = 0; i < headerRow.LastCellNum; i++)
                {
                    dt.Columns.Add(headerRow.GetCell(i).ToString());
                }

                //填入數值
                for (int i = 1; i <= sheet.LastRowNum; i++)
                {
                    IRow row = sheet.GetRow(i);
                    DataRow dataRow = dt.NewRow();
                    for (int j = 0; j < row.LastCellNum; j++)
                    {
                        ICell cell = row.GetCell(j);
                        if (cell != null)
                        {
                            dataRow[j] = cell.ToString();
                        }
                    }
                    dt.Rows.Add(dataRow);
                }
            }
            return dt;
        }

        static void HtmlWithAttachment(string empid, string name, string oFrom, string oTo, string sSubject) //附檔寫法要加 , byte[] data
        {
            string temp = oTo;
            //temp = ccMail2; //測試開這行就好
            #region -- 原始寫法 --
            //temp = temp.PadLeft(6, '0');
            //if (maillist[temp] != null)
            //{
            //    temp = (string)maillist[temp];
            //    //temp = ccMail2; //測試開這行就好
            //}
            //else
            //{
            //    Console.WriteLine("no mail address for:" + temp);
            //    temp = ccMail1;
            //} 
            #endregion

            MailMessage oMessage = new MailMessage();
            oMessage.From = new MailAddress(oFrom, displayName);
            oMessage.IsBodyHtml = true;

            oMessage.SubjectEncoding = System.Text.Encoding.UTF8;
            oMessage.BodyEncoding = System.Text.Encoding.UTF8;

            try
            {
                oMessage.To.Add(temp);

                oMessage.Subject = sSubject;
            }catch(Exception e){
                Console.WriteLine("mail Exception:" + temp + " empid:" + empid + " name:" + name);
                //oMessage.To.Add(ccMail1);
                //oMessage.Subject = name + "(員編:" + empid + ")107年度考核通知書(副本)";
            }
          

            //Set the body, NOTE: we expect that the oBody passed is HTML

            StreamReader sr = null;
            string strBody = "";

            //讀取信件範本 
            try
            {
                sr = new StreamReader("./template.html", Encoding.GetEncoding(950), true);
                strBody = sr.ReadToEnd();

            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                sr.Close();
            }

            //增加寄送LOG寫入
            FileStream fs = new FileStream("./SendMailLog.txt", FileMode.Append);
            StreamWriter sw = new StreamWriter(fs);
            try
            {
                //將範本內的特定變數作取代 
                strBody = strBody.Replace("$MemberName$", name);
                //oMessage.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(strBody, null, "text/plain"));
                //oMessage.Body = strBody;
                AlternateView altView = AlternateView.CreateAlternateViewFromString(strBody, null, MediaTypeNames.Text.Html);

                #region -- 信件附圖 --
                if (addImage == "Y")
                {
                    string[] arryImageName = addImageName.Split(',');
                    LinkedResource[] res = new LinkedResource[arryImageName.Length];
  
                    for (int i = 0; i < arryImageName.Length; i++)
                    {
                        //建立連結資源
                        res[i] = new LinkedResource(arryImageName[i]);
                        res[i].ContentId = Guid.NewGuid().ToString();
                    }
                    for (int i = 0; i < arryImageName.Length; i++)
                    {
                        //使用<img src="/img/loading.svg" data-src="cid:..."方式引用內嵌圖片
                        strBody += $@"<div><img src='cid:{res[i].ContentId}'/></div>";
                        //建立AlternativeView
                        altView = AlternateView.CreateAlternateViewFromString(strBody, null, MediaTypeNames.Text.Html);
                    }
                    for (int i = 0; i < arryImageName.Length; i++)
                    {
                        //將圖檔資源加入AlternativeView
                        altView.LinkedResources.Add(res[i]);
                    }
                    //將AlternativeView加入MailMessage
                    
                }
                #endregion

                oMessage.AlternateViews.Add(altView);
                //oMessage.Bcc.Add(ccMail1);
                //oMessage.Bcc.Add(ccMail2);

                // oMessage.CC.Add
                /*
            
                oMessage.CC.Add(ccMail2);
                */

                //MemoryStream ms = new MemoryStream(data);
                if (addFile == "Y")
                {
                    string[] arryFileName = addFileName.Split(',');
                    for (int i = 0; i < arryFileName.Length; i++)
                    {
                        oMessage.Attachments.Add(new Attachment(arryFileName[i]));
                    }
                }

                SmtpClient smtp = new SmtpClient();
                smtp.Credentials = new System.Net.NetworkCredential(mailFrom, mailPassword);
                //smtp.Credentials = new System.Net.NetworkCredential("e27216@metro.taipei", "Ijd:buUC");
                //smtp.Port = 587;
                smtp.Host = "mail.metro.taipei";
                //啟動SSL 
                //smtp.EnableSsl = true;
                smtp.Send(oMessage);
                //template.html
                sw.WriteLine("員編 : " + empid + ",Email : " + temp + ",寄送成功");
            }
            catch (Exception ex)
            {
                Console.WriteLine("寄件失敗:" + temp+ex.ToString());
                sw.WriteLine("員編 : " + empid + ",Email : " + temp + ",寄送失敗");
            }
            finally
            {
                sw.Close();
            }
           
        }
        static void setcolumn(string fieldname, string value, AcroFields pdfFormFields, PdfStamper pdfStamper, int fontsize)
        {
            AcroFields.FieldPosition p;
            IList<AcroFields.FieldPosition> ps = pdfFormFields.GetFieldPositions(fieldname);
            p = ps[0];
            ColumnText ct = new ColumnText(pdfStamper.GetOverContent(p.page));
            Phrase p1 = new Phrase(value, new Font(BaseFont.CreateFont(@"c:\windows\Fonts\kaiu.ttf", BaseFont.IDENTITY_H, BaseFont.EMBEDDED), fontsize));
            p1.Leading = 20;
            ct.SetSimpleColumn(p1, p.position.Left, p.position.Bottom, p.position.Right, p.position.Top, 18, Element.ALIGN_LEFT);
            ct.Go();
            pdfFormFields.RemoveField(fieldname);

        }
        static void sendMail(string name, string empid, string dept, string title, string degree101, string degreelist, string degree102, string type, string score, string level, string desc, string password)
        {
            string pdfTemplate = "./reviewtmp.pdf";
            string eid = Int16.Parse(empid).ToString("D6");


            PdfReader pdfReader = new PdfReader(pdfTemplate);
            MemoryStream memory = new MemoryStream();
            PdfStamper pdfStamper = new PdfStamper(pdfReader, memory);
            pdfStamper.SetEncryption(true, password, password, PdfWriter.AllowScreenReaders);


            PdfContentByte content = pdfStamper.GetOverContent(1);



            AcroFields pdfFormFields = pdfStamper.AcroFields;

            BaseFont chinese = BaseFont.CreateFont(@"c:\windows\Fonts\kaiu.ttf", BaseFont.IDENTITY_H, BaseFont.NOT_EMBEDDED);
            //BaseFont bfChinese = BaseFont.createFont("STSong-Light", "UniGB-UCS2-H", BaseFont.NOT_EMBEDDED);
            iTextSharp.text.Font FontChinese = new iTextSharp.text.Font(chinese, 12, iTextSharp.text.Font.NORMAL);
            /*
             *   Dim p As AcroFields.FieldPosition
                  Dim ps As IList(Of AcroFields.FieldPosition) = pdfformfields.GetFieldPositions("Title")
                  p = ps(0)
                  Dim ct As ColumnText = New ColumnText(Pdfstamper.GetOverContent(p.page))
                  ct.SetSimpleColumn(New Phrase("101年度***認證初級考試(樣張)", New Font(BaseFont.CreateFont("c:\windows\fonts\kaiu.ttf", BaseFont.IDENTITY_H, BaseFont.EMBEDDED), 12)), p.position.Left, p.position.Bottom, p.position.Right, p.position.Top, 12, Element.ALIGN_LEFT)
                  ct.Go()
                  pdfformfields.RemoveField("Title")
             * 
             * 
             * */



            setcolumn("name", name, pdfFormFields, pdfStamper, 18);
            setcolumn("name0", name.Substring(0, name.Length - 1), pdfFormFields, pdfStamper, 16);
            setcolumn("empid", eid, pdfFormFields, pdfStamper, 16);
            setcolumn("dept", dept, pdfFormFields, pdfStamper, 16);
            setcolumn("title", title, pdfFormFields, pdfStamper, 16);
            setcolumn("degree101", degree101, pdfFormFields, pdfStamper, 16);
            setcolumn("degreelist", degreelist, pdfFormFields, pdfStamper, 16);
            setcolumn("degree102", degree102, pdfFormFields, pdfStamper, 16);
            setcolumn("type", type, pdfFormFields, pdfStamper, 18);
            setcolumn("score", score, pdfFormFields, pdfStamper, 16);
            setcolumn("level", level, pdfFormFields, pdfStamper, 16);
            setcolumn("desc", desc, pdfFormFields, pdfStamper, 16);
            setcolumn("date", senddate, pdfFormFields, pdfStamper, 14);
            pdfStamper.FormFlattening = true;

            pdfStamper.Close();
            memory.Flush();
            memory.Close();
            byte[] pdfByte = memory.ToArray();

            //HtmlWithAttachment(eid, name, mailFrom, pdfByte);
        }


    }
}
