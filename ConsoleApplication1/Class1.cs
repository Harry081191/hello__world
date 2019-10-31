using System;
using System.IO;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Net;
using System.Net.Mail;



using System.Data.SqlClient;
using System.Reflection;




using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Collections.Generic;
using System.Text;


namespace ConsoleApplication1
{
    /// <summary>
    /// Class1 的摘要描述。
    /// </summary>
    class Class1
    {
        static DataTable maillist = new DataTable();
        static string connStr = "server=hnamgt.trtc.com.tw; database=HUDB; uid=huadmin; pwd=Db!sA@mail.trtc.com.tw@2006;";
        static string mailFrom = "human@metro.taipei";
        static string ccMail1 = "yuan1246@gmail.com";      
        static string ccMail2 = "e27216@metro.taipei";
        static string displayName = "臺北捷運公司人力處";
        static string isTest = "Y";
        static string testEmpID;
        static string addFile;
        static string addFileName;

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
                Console.WriteLine("是否為測試信或指定送信(Y/N) : ");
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
                }

                Console.WriteLine("寄件者中文名稱 : ");
                displayName = Console.ReadLine();
                Console.WriteLine("寄件者中文名稱 : " + displayName);

                Console.WriteLine("寄件者信箱 : ");
                mailFrom = Console.ReadLine();
                Console.WriteLine("寄件者信箱 : " + mailFrom);

                Console.WriteLine("請輸入主旨 : ");
                filename = Console.ReadLine();
                Console.WriteLine("主旨 : " + filename);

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
                    #region -- 依照在職人員寄送 --
                    for (int i = 0; i < maillist.Rows.Count; i++)
                    {
                        HtmlWithAttachment(maillist.Rows[i][0].ToString(), maillist.Rows[i][2].ToString(), mailFrom, maillist.Rows[i][1].ToString(), filename);
                        Console.WriteLine("send mail to :" + maillist.Rows[i][0].ToString() + ", " + maillist.Rows[i][1].ToString());
                        System.Threading.Thread.Sleep(500);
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
            //DataSet t = new DataSet();
            //修改email取得條件，若無指定email則取公司email
            string strCom = "SELECT A.[EMP_ID] ,A.[OFFICIAL_EMAIL_ADDR] AS [EMAIL_ADDR] ,A.NAME FROM [HU].[dbo].[HUDATA] A LEFT JOIN [HU].[dbo].[HUBASIC] B ON B.EMP_ID = A.EMP_ID WHERE ISNULL(B.QUIT_DATE,'') = ''";
            /*strCom += " AND A.EMP_ID IN('000130','000137','000151','000183','000416','000462','000468','001139','001147','001181','001205','001280','001295','001316','001353','001420','001480','001532','001542','001565'," +
"'001649','001668','001743','001753','001754','001787','001992','002042','002079','010012','010065','020037','020046','020065','020141','020155','020275','020314','020319','020387'," +
"'020392','020483','020501','020578','020599','020612','020764','020771','020834','020852','021034','021046','021058','021077','021145','021281','021307','021376','021387','021391'," +
"'021412','021450','021453','021455','021474','021479','021498','021509','021513','021538','021637','021650','021679','021700','021829','021833','021877','021921','021924','021932'," +
"'021952','021963','021972','021973','021994','021997','022019','022035','022037','022042','022045','022056','022077','022094','022096','022097','022219','000178','000201','000204'," +
"'000427','000508','000883','000970','000980','001177','001228','001394','001397','001427','001511','001535','001640','001888','001908','001909','001922','001961','002014','002028'," +
"'002093','020035','020045','020135','020149','020185','020231','020237','020260','020288','020301','020336','020435','020453','020464','020516','020560','020667','020732','020735'," +
"'020743','020745','020769','020799','020822','020836','020851','020957','020968','021044','021068','021087','021185','021215','021227','021259','021310','021350','021367','021399'," +
"'021497','021511','021545','021548','021721','021817','021846','021875','022144','022149','022248','022258','022324','022329','022421','022427','022541','022563','022588','022591'," +
"'022630','022748','022778','022820','022823','022846','022886','022908','022919','023050','023193','022250','022260','022267','022308','022380','022389','022400','022405','022454'," +
"'022487','022511','022525','022574','022579','022609','022664','022717','022812','022861','022900','022924','022969','022971','023084','023092','023179','023206','023220','000072'," +
"'000097','000127','000131','000153','000156','000634','000941','000946','000987','001187','001293','001378','001403','001413','001458','001482','001553','001559','001621','001626'," +
"'001651','001656','001709','001741','001758','001765','001796','001805','001819','001822','001859','001864','001941','001977','002006','010046','020058','020069','020092','020095'," +
"'020197','020201','020256','020267','020276','020369','020421','020472','020484','020521','020554','020585','020607','020611','020811','020859','020884','020918','020990','021035'," +
"'021036','021091','021097','021101','021111','021169','021201','021231','021241','021288','021329','021442','021463','021465','021506','021516','021524','021585','021635','021669'," +
"'021707','021763','021764','021828','021942','021948','022006','022021','022049','022139','022140','022226','022293','022381','022387','022450','022491','022507','022531','022546'," +
"'022628','022671','022683','022707','022751','022782','022789','022809','022954','023000','023039','023049','023069','023143','023201','000136','000149','000259','000283','000354'," +
"'000438','000469','000475','000802','000810','000925','001045','001252','001384','001531','001540','001543','001562','001598','001623','001666','001672','001699','001913','010011'," +
"'020031','020142','020204','020215','020264','020271','020289','020398','020400','020459','020577','020580','020639','020687','020824','020838','020840','020849','020895','020945'," +
"'020969','021019','021048','021135','021165','021203','021206','021214','021280','021283','021369','021390','021424','021445','021508','021525','021539','021598','021610','021661'," +
"'021722','021725','021745','021781','021839','021854','021906','021927','021937','021941','021946','021956','021962','021977','021979','022034','022044','022068','022073','022083'," +
"'022137','022191','022213','022295','022392','022403','022444','022457','022461','022543','022545','022554','022608','022679','022838','022915','022918','022953','022964','023073'," +
"'023074','023096','023164','023166','023180','023183','023195','000485','000654','000678','000776','000788','000985','001111','001219','001243','001271','001276','001472','001489'," +
"'001519','001580','001625','001681','001781','001807','001898','001933','001952','001967','001974','002065','002104','010050','020130','020198','020220','020222','020346','020368'," +
"'020515','020551','020573','020630','020652','020713','020901','020902','020932','020934','020988','021098','021156','021245','021251','021266','021270','021287','021318','021533'," +
"'021599','021603','021629','021760','021895','021898','022016','022030','022070','022118','022155','022161','022164','022331','022342','022481','022492','022501','022593','022596'," +
"'022599','022603','022624','022633','022638','022640','022655','022687','022756','022770','022878','022892','022897','022950','023007','023045','023130','023155','023158','000080'," +
"'000162','000489','000986','001056','001201','001237','001246','001286','001310','001360','001476','001527','001529','001551','001561','001602','001670','001686','001730','001780'," +
"'001799','001803','001845','001894','001897','002029','010007','010057','020088','020180','020252','020278','020340','020364','020370','020399','020424','020471','020492','020549'," +
"'020575','020600','020613','020694','020757','020900','020913','021008','021119','021244','021262','021292','021300','021333','021347','021550','021557','021802','021805','021894'," +
"'021970','022012','022015','022089','022134','022148','022163','022170','022171','022180','022221','022246','022259','022334','022359','022366','022428','022435','022539','022573'," +
"'022595','022602','022701','022734','022784','022808','022882','022903','022952','022987','023006','023047','023202','000050','000096','000154','000492','000743','000746','000769'," +
"'000807','000855','001019','001100','001214','001221','001230','001282','001349','001355','001380','001418','001454','001469','001492','001573','001574','001583','001588','001638'," +
"'001695','001716','001794','001825','001830','001903','001915','001972','002007','002121','010032','020021','020084','020090','020154','020163','020172','020200','020225','020249'," +
"'020333','020403','020412','020507','020584','020609','020673','020685','020715','020773','020774','020787','020870','020944','020955','021023','021082','021090','021105','021115'," +
"'021120','021337','021365','021374','021404','021417','021421','021443','021486','021490','021500','021567','021589','021605','021627','021652','021657','021753','021759','021803'," +
"'021835','021874','021926','021945','021957','022024','022162','022206','022211','022214','022233','022239','022286','022294','022362','022399','022402','022407','022408','022430'," +
"'022503','022509','022805','022870','022941','022986','023077','023094','023113','023153','000177','000219','000365','000372','000981','000984','001151','001190','001241','001248'," +
"'001258','001278','001313','001337','001342','001369','001395','001436','001509','001521','001528','001570','001617','001685','001697','001883','001889','001980','002000','002027'," +
"'002062','002067','002069','002103','002110','002119','010072','020157','020162','020216','020242','020281','020312','020391','020430','020461','020489','020537','020562','020689'," +
"'020738','020744','020766','020808','020823','020833','020841','020846','021193','021197','021217','021229','021341','021416','021475','021496','021499','021552','021670','021692'," +
"'021702','021782','021784','021787','021922','021965','022081','022091','022165','022168','022251','022266','022325','022343','022353','022414','022432','022452','022500','022557'," +
"'022567','022600','022605','022803','022830','022843','023020','023122','023126','023129','023134','023167')";*/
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
            DataTable dtResult = new DataTable();

            try
            {
                sqlDA.Fill(dtResult);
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
                oMessage.Body = strBody;
                //oMessage.Bcc.Add(ccMail1);
                //oMessage.Bcc.Add(ccMail2);

               // oMessage.CC.Add
                /*
            
                oMessage.CC.Add(ccMail2);
                */
          
                //MemoryStream ms = new MemoryStream(data);
                if (addFile == "Y")
                {
                    oMessage.Attachments.Add(new Attachment(addFileName));
                }

                SmtpClient smtp = new SmtpClient();
                smtp.Credentials = new System.Net.NetworkCredential("human@metro.taipei", "Txc9PnUL!");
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
