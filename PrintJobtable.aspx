<%@ Page language="c#" Codebehind="PrintJobtable.aspx.cs" AutoEventWireup="false" Inherits="ApplicationForm.PrintJobtable" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>臺北大眾捷運股份有限公司新進人員履歷資料表</title>
		<meta name="GENERATOR" content="Microsoft Visual Studio .NET 7.1">
		<meta name="CODE_LANGUAGE" content="C#">
		<meta name="vs_defaultClientScript" content="JavaScript">
		<meta name="vs_targetSchema" content="http://schemas.microsoft.com/intellisense/ie5">
		<style type="text/css"> @media Print { .print { DISPLAY: none }}
		</style>
	</HEAD>
	<body MS_POSITIONING="FlowLayout">
		<form id="Form1" method="post" runat="server">
			<FONT face="新細明體"></FONT><FONT face="新細明體"></FONT><FONT face="新細明體"></FONT><FONT face="新細明體">
			</FONT><FONT face="新細明體"></FONT><FONT face="新細明體"></FONT><FONT face="新細明體"></FONT>
			<FONT face="新細明體"></FONT><FONT face="新細明體"></FONT><FONT face="新細明體"></FONT><FONT face="新細明體">
			</FONT><FONT face="新細明體"></FONT><FONT face="新細明體"></FONT><FONT face="新細明體"></FONT>
			<FONT face="新細明體"></FONT><FONT face="新細明體"></FONT><FONT face="新細明體"></FONT><FONT face="新細明體">
			</FONT><FONT face="新細明體"></FONT><FONT face="新細明體"></FONT><FONT face="新細明體"></FONT>
			<FONT face="新細明體"></FONT><FONT face="新細明體"></FONT><FONT face="新細明體"></FONT><FONT face="新細明體">
			</FONT><FONT face="新細明體"></FONT><FONT face="新細明體"></FONT><FONT face="新細明體"></FONT>
			<FONT face="新細明體"></FONT><FONT face="新細明體"></FONT>
			<BR>
			<p class="noprint" align="center"><asp:button style="Z-INDEX: 0; FONT-SIZE: medium; FONT-WEIGHT: bold" id="Button3" class="print"
					runat="server" Text="儲存報名表"></asp:button><input style="FONT-SIZE: medium; FONT-WEIGHT: bold" class="print" onclick="javascript:window.print();"
					value="列印報名表" type="button" name="btnPrint1">
				<asp:button style="FONT-SIZE: medium; FONT-WEIGHT: bold" id="Button1" class="print" runat="server"
					Text="儲存繳費單"></asp:button>
				<asp:button style="Z-INDEX: 0; FONT-SIZE: medium; FONT-WEIGHT: bold" id="Button4" class="print"
					runat="server" Text="列印繳費單"></asp:button><asp:label id="LB_ExamID" runat="server" Visible="False"></asp:label></p>
			<P class="noprint" align="center"><FONT face="新細明體"></FONT>&nbsp;</P>
			<P align="right"><asp:table id="Table1" runat="server"></asp:table></P>
			<center><font size="6" face="標楷體">臺北大眾捷運股份有限公司</font><br>
				<font size="5" face="標楷體">報名表</font></center>
			<br>
			<table id="headerTable" border="1" width="100%" height="117">
				<TBODY>
					<tr>
						<td height="34" width="13%"><font size="2" face="標楷體">姓名</font></td>
						<td height="34" width="16%"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_name" runat="server"></asp:label></font></td>
						<td height="34" width="10%"><font size="2" face="標楷體">報考類科</font></td>
						<td height="34" width="17%"><font size="2" face="標楷體"><asp:label id="LB_titletype" runat="server"></asp:label><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_title" runat="server"></asp:label></font></td>
						<td height="34" width="6%"><font size="2" face="標楷體">性別</font></td>
						<td height="34" width="14%"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_sex" runat="server"></asp:label></font></td>
						<td style="HEIGHT: 228px" height="228" rowSpan="6" width="27%" colSpan="2"><font face="標楷體">(請黏貼最近半年內，一吋正面半身照片，照片背面請註明報考類別及姓名。)(未貼照片視同資格不符)</font></td>
					</tr>
					<tr>
						<td height="34" width="13%"><font size="2" face="標楷體">身分證字號</font></td>
						<td height="34" width="26%" colSpan="2"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_personid" runat="server"></asp:label></font></td>
						<td height="34" width="17%"><font size="2" face="標楷體">出生日</font></td>
						<td height="34" width="14%" colSpan="2"><font size="2" face="標楷體">民國&nbsp;
								<asp:label id="LB_birthdayy" runat="server"></asp:label><font size="2" face="標楷體">年
									<asp:label id="LB_birthdaym" runat="server"></asp:label><font size="2" face="標楷體">月
										<asp:label id="LB_birthdayd" runat="server"></asp:label><font size="2" face="標楷體">日</font></font></font></font>
						</td>
					</tr>
					<tr>
						<td height="34" width="13%"><font size="2" face="標楷體">戶籍地址</font></td>
						<td height="34" width="68%" colSpan="5"><font size="2" face="標楷體">&nbsp;<asp:label id="LB_permzip" runat="server"></asp:label>&nbsp;&nbsp;
								<asp:label id="LB_permadd" runat="server"></asp:label></font></td>
					</tr>
					<tr>
						<td height="34" width="13%"><font size="2" face="標楷體">通訊地址</font></td>
						<td height="34" width="68%" colSpan="5"><font size="2" face="標楷體">&nbsp;<asp:label id="LB_homezip" runat="server"></asp:label>&nbsp;&nbsp;
								<asp:label id="LB_homeadd" runat="server"></asp:label></font></td>
					</tr>
					<tr>
						<td height="34" width="11%"><font size="2" face="標楷體">戶籍電話</font></td>
						<td height="34" width="16%"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_permtel" runat="server"></asp:label></font></td>
						<td height="34" width="10%"><font size="2" face="標楷體">通訊電話</font></td>
						<td height="34" width="12%" colSpan="3"><font size="2" face="標楷體">(日)
								<asp:label id="LB_hometelday" runat="server"></asp:label>(夜)
								<asp:label id="LB_hometelnight" runat="server"></asp:label></font></td>
					</tr>
					<tr>
						<td style="HEIGHT: 33px" height="33" width="11%"><font size="2" face="標楷體">行動電話</font></td>
						<td style="HEIGHT: 33px" height="33" width="16%"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_mobile" runat="server"></asp:label></font></td>
						<td style="HEIGHT: 33px" height="33" width="10%"><font size="2" face="標楷體">服役類別</font></td>
						<td style="HEIGHT: 33px" height="33" width="12%" colSpan="3"><font size="2" face="標楷體">&nbsp;<asp:label id="LB_armstype" runat="server"></asp:label>&nbsp;
								<asp:label id="LB_armstype1" runat="server"></asp:label>&nbsp;
								<asp:label id="LB_armstype2" runat="server"></asp:label></font></td>
					</tr>
					<tr>
						<td height="34" width="13%" colSpan="8"><font size="3" face="標楷體"><b>
									<center>
									學歷一</b>(請由高至低填寫)</font></CENTER></FONT></td>
					</tr>
					<tr>
						<td height="34" width="13%"><font size="2" face="標楷體">學校名稱</font></td>
						<td height="34" width="16%" colSpan="2"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_firstschool" runat="server"></asp:label></font></td>
						<td height="34" width="13%"><font size="2" face="標楷體">科系所</font></td>
						<td height="34" width="16%" colSpan="2"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_firstdepartment" runat="server"></asp:label></font></td>
						<td height="34" width="10%"><font size="2" face="標楷體">畢(肄)業</font></td>
						<td height="34" width="16%"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_firstgraduate" runat="server"></asp:label></font></td>
					</tr>
					<tr>
						<td height="34" width="10%"><font size="2" face="標楷體">修業期間</font></td>
						<td height="34" width="20%" colSpan="2"><font size="2" face="標楷體">西元
								<asp:label id="LB_firststarty" runat="server"></asp:label>年
								<asp:label id="LB_firststartm" runat="server"></asp:label>月至
								<asp:label id="LB_firstendy" runat="server"></asp:label>年
								<asp:label id="LB_firstendm" runat="server"></asp:label>月</font></td>
						<td height="34" width="10%"><font size="2" face="標楷體">日(夜)間部</font></td>
						<td height="34" width="20%" colSpan="2"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_firstclass" runat="server"></asp:label></font></td>
						<td height="34" width="10%"><font size="2" face="標楷體">學位</font></td>
						<td height="34" width="16%"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_firstlev" runat="server"></asp:label></font></td>
					</tr>
					<tr>
						<td height="34" width="13%" colSpan="8"><b>
								<center><font size="3" face="標楷體">學歷二</font>
							</b></CENTER></td>
					</tr>
					<tr>
						<td height="34" width="13%"><font size="2" face="標楷體">學校名稱</font></td>
						<td height="34" width="16%" colSpan="2"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_secondschool" runat="server"></asp:label><br>
							</font>
						</td>
						<td height="34" width="13%"><font size="2" face="標楷體">科系所</font></td>
						<td height="34" width="16%" colSpan="2"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_seconddepartment" runat="server"></asp:label></font></td>
						<td height="34" width="10%"><font size="2" face="標楷體">畢(肄)業</font></td>
						<td height="34" width="16%"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_secondgraduate" runat="server"></asp:label></font></td>
					</tr>
					<tr>
						<td height="34" width="10%"><font size="2" face="標楷體">修業期間</font></td>
						<td height="34" width="20%" colSpan="2">&nbsp;<font size="2" face="標楷體">西元<asp:label id="LB_secondstarty" runat="server"></asp:label>年
								<asp:label id="LB_secondstartm" runat="server"></asp:label>月至
								<asp:label id="LB_secondendy" runat="server"></asp:label>年
								<asp:label id="LB_secondendm" runat="server"></asp:label>月</font></td>
						<td height="34" width="10%"><font size="2" face="標楷體">日(夜)間部</font></td>
						<td height="34" width="20%" colSpan="2"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_secondclass" runat="server"></asp:label></font></td>
						<td height="34" width="10%"><font size="2" face="標楷體">學位</font></td>
						<td height="34" width="16%"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_secondlev" runat="server"></asp:label></font></td>
					</tr>
					<tr>
						<td height="34" width="13%" colSpan="8"><b>
								<center><font size="3" face="標楷體">學歷三</font>
							</b></CENTER></td>
					</tr>
					<tr>
						<td height="34" width="13%"><font size="2" face="標楷體">學校名稱</font></td>
						<td height="34" width="16%" colSpan="2"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_thirdschool" runat="server"></asp:label>
							</font>
						</td>
						<td height="34" width="13%"><font size="2" face="標楷體">科系所</font></td>
						<td height="34" width="16%" colSpan="2"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_thirddepartment" runat="server"></asp:label><FONT face="新細明體"></FONT></font></td>
						<td height="34" width="10%"><font size="2" face="標楷體">畢(肄)業</font></td>
						<td height="34" width="16%"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_thirdgraduate" runat="server"></asp:label><FONT face="新細明體"></FONT></font></td>
					</tr>
					<tr>
						<td height="34" width="10%"><font size="2" face="標楷體">修業期間</font></td>
						<td height="34" width="20%" colSpan="2">&nbsp;<font size="2" face="標楷體">西元<asp:label id="LB_thirdstarty" runat="server"></asp:label>年
								<asp:label id="LB_thirdstartm" runat="server"></asp:label>月至
								<asp:label id="LB_thirdendy" runat="server"></asp:label>年
								<asp:label id="LB_thirdendm" runat="server"></asp:label>月</font></td>
						<td height="34" width="10%"><font size="2" face="標楷體">日(夜)間部</font></td>
						<td height="34" width="20%" colSpan="2"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_thirdclass" runat="server"></asp:label></font></td>
						<td height="34" width="10%"><font size="2" face="標楷體">學位</font></td>
						<td height="34" width="16%"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_thirdlev" runat="server"></asp:label></font></td>
					</tr>
					<tr>
						<td height="34" width="13%" colSpan="8"><font size="3" face="標楷體"><b>
									<center>
									工作經歷一</b>(請由最近的經歷開始填)</font></CENTER></td>
					</tr>
					<tr>
						<td height="34" width="13%"><font size="2" face="標楷體">公司名稱</font></td>
						<td height="34" width="16%" colSpan="2"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_huexpname1" runat="server"></asp:label><FONT face="新細明體"></FONT></font></td>
						<td height="34" width="13%"><font size="2" face="標楷體">職位</font></td>
						<td height="34" width="16%" colSpan="2"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_huexpserve1" runat="server"></asp:label></font></td>
						<td height="34" width="10%"><font size="2" face="標楷體">薪資</font></td>
						<td height="34" width="16%"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_huexppay1" runat="server"></asp:label></font></td>
					</tr>
					<tr>
						<td height="34" width="10%"><font size="2" face="標楷體">在職期間</font></td>
						<td height="34" width="20%" colSpan="3"><font size="2" face="標楷體"><asp:label id="LB_huexpstart1y" runat="server"></asp:label>年
								<asp:label id="LB_huexpstart1m" runat="server"></asp:label>月至
								<asp:label id="LB_huexpend1y" runat="server"></asp:label>年
								<asp:label id="LB_huexpend1m" runat="server"></asp:label>月</font></td>
						<td height="34" width="10%"><font size="2" face="標楷體">離職原因</font></td>
						<td height="34" width="20%" colSpan="3"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_huexpleave1" runat="server"></asp:label></font></td>
					</tr>
					<tr>
						<td height="34" width="13%" colSpan="8"><font size="3" face="標楷體"><b>
									<center>
									工作經歷二</b><font></B></font></CENTER></font></td>
					</tr>
					<tr>
						<td height="34" width="13%"><font size="2" face="標楷體">公司名稱</font></td>
						<td height="34" width="16%" colSpan="2"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_huexpname2" runat="server"></asp:label><FONT face="新細明體">&nbsp;</FONT></font></td>
						<td height="34" width="13%"><font size="2" face="標楷體">職位</font></td>
						<td height="34" width="16%" colSpan="2"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_huexpserve2" runat="server"></asp:label></font></td>
						<td height="34" width="10%"><font size="2" face="標楷體">薪資</font></td>
						<td height="34" width="16%"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_huexppay2" runat="server"></asp:label></font></td>
					</tr>
					<tr>
						<td height="34" width="10%"><font size="2" face="標楷體">在職期間</font></td>
						<td height="34" width="20%" colSpan="3"><font size="2" face="標楷體"><asp:label id="LB_huexpstart2y" runat="server"></asp:label>年
								<asp:label id="LB_huexpstart2m" runat="server"></asp:label>月至
								<asp:label id="LB_huexpend2y" runat="server"></asp:label>年
								<asp:label id="LB_huexpend2m" runat="server"></asp:label>月</font></td>
						<td height="34" width="10%"><font size="2" face="標楷體">離職原因</font></td>
						<td height="34" width="20%" colSpan="3"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_huexpleave2" runat="server"></asp:label></font></td>
					</tr>
					<tr>
						<td height="34" width="13%" colSpan="8"><font size="3" face="標楷體"><b>
									<center>
									特殊條件</b><font></B></font></CENTER></font></td>
					</tr>
					<tr>
						<td height="34" width="13%"><font size="2" face="標楷體">資格條件要求證照</font></td>
						<td height="34" width="16%" colSpan="2"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_huexam1" runat="server"></asp:label><br>
							</font>
						</td>
						<td height="34" width="10%" colSpan="2"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_huexam2" runat="server"></asp:label><br>
							</font>
						</td>
						<td height="34" width="12%" colSpan="3"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_huexam3" runat="server"></asp:label><br>
							</font>
						</td>
					</tr>
					<tr>
						<td height="34" width="13%" colSpan="2"><font size="2" face="標楷體">您是否領有身心障礙手冊(舊制)？</font></td>
						<td height="34" width="16%" colSpan="2"><FONT size="2" face="標楷體"><asp:label id="LB_handicap" runat="server"></asp:label>&nbsp;
								<asp:label id="LB_handicaplevel" runat="server"></asp:label>&nbsp;
								<asp:label id="LB_handicapregion" runat="server"></asp:label></FONT></td>
						<td height="34" width="13%" colSpan="2"><font size="2" face="標楷體">您是否領有身心障礙證明(新制)？</font></td>
						<td height="34" width="16%" colSpan="2"><FONT size="2" face="標楷體"><asp:label id="LB_handicapnew" runat="server"></asp:label>&nbsp;
								<asp:label id="LB_handicaplevelnew" runat="server"></asp:label>&nbsp;
								<asp:label id="LB_handicapregionnew" runat="server"></asp:label></FONT></td>
					</tr>
					<tr>
						<td height="34" width="13%" colSpan="2"><font size="2" face="標楷體">您是否曾經患過重病或受傷？若有請敘述之</font></td>
						<td height="34" width="16%" colSpan="2"><font size="2" face="標楷體"><asp:label id="LB_health" runat="server"></asp:label></font></td>
						<td height="34" width="13%" colSpan="3"><font size="2" face="標楷體">您是否能擔任三班輪值工作？</font></td>
						<td height="34" width="16%"><font size="2" face="標楷體"><asp:label id="LB_will" runat="server"></asp:label></font></td>
					</tr>
					<tr>
						<td height="34" width="13%" colSpan="2"><font size="2" face="標楷體">您是否曾任職軍公教人員？</font></td>
						<td height="34" width="16%" colSpan="2"><font size="2" face="標楷體"><asp:label id="LB_isgov" runat="server"></asp:label><br>
								任職期間：
								<asp:label id="LB_govstarty" runat="server"></asp:label>年
								<asp:label id="LB_govstartm" runat="server"></asp:label>月至
								<asp:label id="LB_govendy" runat="server"></asp:label>年
								<asp:label id="LB_govendm" runat="server"></asp:label>月</font></td>
						<td height="34" width="13%" colSpan="3"><font size="2" face="標楷體">是否支領月退休俸？</font></td>
						<td height="34" width="16%"><font size="2" face="標楷體"><asp:label id="LB_isretiremny" runat="server"></asp:label><br>
							</font>
						</td>
					</tr>
					<tr>
						<td height="34" width="13%" colSpan="2"><font size="2" face="標楷體">報考含高空作業之類科者，是否願意從事該項作業？</font></td>
						<td height="34" width="16%" colSpan="2"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_willhigh" runat="server"></asp:label></font></td>
						<td height="34" width="13%" colSpan="3"><font size="2" face="標楷體">您是否具有原住民身分？</font></td>
						<td height="34" width="16%"><font size="2" face="標楷體">
								<asp:label id="LB_native_role" runat="server"></asp:label><br>
								<asp:label id="LB_native" runat="server"></asp:label><br>
								<asp:label id="LB_region" runat="server"></asp:label></font></td>
					</tr>
					<tr>
						<td height="34" width="13%" colSpan="2"><font style="Z-INDEX: 0" size="2" face="標楷體">是否為大陸人士？</font></td>
						<td height="34" width="16%" colSpan="2"><font size="2" face="標楷體"><FONT face="新細明體">&nbsp;</FONT><asp:label id="LB_china" runat="server"></asp:label></font></td>
						\
					</tr>
					<tr>
						<td width="100%" colSpan="8">
							<p style="MARGIN-TOP: 0px; MARGIN-BOTTOM: 0px"><font size="3" face="標楷體"><b>報考應備文件檢核表：為免影響個人權益，請於郵寄前再次詳閱招募新進人員作業說明，並確認資格條件相符後，備齊下列文件，以A4紙張列(影)印，由上而下按序號靠左裝訂整齊。應備文件不全或資格條件不符者，不得以任何理由要求補附文件、退件或變更報考類科。</b></font></p>
							</FONT><font size="5" face="標楷體"><font size="6" face="標楷體"><font size="3" face="標楷體">
										<p style="MARGIN-TOP: 0px; TEXT-INDENT: -32px; MARGIN-BOTTOM: 0px; MARGIN-LEFT: 32px"><IMG border="0" src="checkbox.GIF" width="15" height="15">1.報名費繳費證明單：請於繳費（新臺幣600元整）後，檢附加蓋超商收款章之繳款單收執聯或ATM轉帳交易明細表+繳款單收執聯。</p>
										<p style="MARGIN-TOP: 0px; TEXT-INDENT: -32px; MARGIN-BOTTOM: 0px; MARGIN-LEFT: 32px"><IMG border="0" src="checkbox.GIF" width="15" height="15">2.報名表：本報名表已於黏貼照片處貼妥「照片」(照片背面請填寫報考類別及姓名)及於報名表頁末簽名欄上「簽名」。</p>
										<p style="MARGIN-TOP: 0px; TEXT-INDENT: -32px; MARGIN-BOTTOM: 0px; MARGIN-LEFT: 32px"><IMG border="0" src="checkbox.GIF" width="15" height="15">3.自傳。</p>
										<p style="MARGIN-TOP: 0px; TEXT-INDENT: -32px; MARGIN-BOTTOM: 0px; MARGIN-LEFT: 32px"><IMG border="0" src="checkbox.GIF" width="15" height="15">4.畢業證書正反面影本：教育部認可之國內外學校畢業證書 
											(結業證書須加附資格證明書）；國外學歷須附中文譯本，並須依教育部訂頒之「大學辦理國外學歷採認辦法」，檢附經我國駐外館處驗證之國外學歷證件影本、國外學歷歷年成績證明影本、入出國主管機關核發之入出國紀錄（包括國外學歷修業之起迄期間）各1份。</p>
										<p style="MARGIN-TOP: 0px; TEXT-INDENT: -32px; MARGIN-BOTTOM: 0px; MARGIN-LEFT: 32px"><IMG border="0" src="checkbox.GIF" width="15" height="15">5.各類科資格條件中，要求應加附之文件、證照正反面影本，未要求者免付。</p>
										<P style="MARGIN-TOP: 0px; TEXT-INDENT: 0px; MARGIN-BOTTOM: 0px; MARGIN-LEFT: 32px">&nbsp;
											<IMG border="0" src="checkbox.GIF" width="15" height="15"> (1)語文證照&nbsp;<IMG border="0" src="checkbox.GIF" width="15" height="15">
											(2)護理、救護相關證書、證明&nbsp;&nbsp;</P>
										<p style="MARGIN-TOP: 0px; TEXT-INDENT: -32px; MARGIN-BOTTOM: 0px; MARGIN-LEFT: 32px"><IMG border="0" src="checkbox.GIF" width="15" height="15">6.特殊身分證明正反面影本：身心障礙或原住民等特殊身分之證明文件正、反面影本。</p>
										<p style="MARGIN-TOP: 0px; TEXT-INDENT: -32px; MARGIN-BOTTOM: 0px; MARGIN-LEFT: 32px"><IMG border="0" src="checkbox.GIF" width="15" height="15">7.戶籍謄本：曾更改姓名者，及大陸人士在台設籍滿10年以上者，請檢附足以證明之戶籍謄本。</p>
									</font></font></font>
						</td>
					</tr>
				</TBODY>
			</table>
			<table border="0" cellSpacing="1">
				<tr>
					<td height="34">
						<P style="MARGIN-TOP: 0px; MARGIN-BOTTOM: 0px"><font size="3" face="標楷體">一、本公司為人事管理之目的，蒐集台端本表所填之資料(類別為C001辨識個人者、C003政府資料中之辨識者、C011個人描述、C021家庭情形、C051學校紀錄、C052資格或技術、C061現行之受僱情形、C062僱用經過、C063離職經過、C064工作經驗、C068薪資與預扣款、C111健康紀錄等)，作為報名必要之審核處理及利用，其利用期間自填表日起至執行業務所必須之保存期間，在本公司營運處所範圍內，僅以電子檔或紙本形式，提供予本公司作為去識別化後之統計分析及提供更佳服務之用，台端若選擇不提供相關資料，本公司將無法進行必要之審核及處理，致無法提供台端相關服務；另台端得請求查詢或閱覽、製給複製本(得酌收必要成本費)、停止蒐集處理或利用、刪除。
							</font>
						</P>
						<P style="MARGIN-TOP: 0px; MARGIN-BOTTOM: 0px"><FONT size="3" face="標楷體">台端對上開告知已閱讀瞭解並同意本公司之蒐集處理及利用台端之個人資料，並自本次甄試結果查詢日起保存1年時間，屆時即銷毀。
							</FONT>
						</P>
						<P style="MARGIN-TOP: 0px; MARGIN-BOTTOM: 0px"><FONT size="3" face="標楷體"><font size="3" face="標楷體">二、一般類組人員未來如要升遷行車人員職務，仍需依臺北市大眾捷運系統行車人員技能體格檢查規則規定，接受行車人員體格檢查合格，始得升任或轉任。</font></FONT></P>
						<P style="MARGIN-TOP: 0px; MARGIN-BOTTOM: 0px"><FONT size="3" face="標楷體"><FONT size="3" face="標楷體">三、本人已詳閱並同意貴公司招募新進人員作業說明內容，及確認本表(含自傳)所填各項內容均屬實、應備文件已備齊，且未有虛偽不實及偽造、變造證明文件等情事，否則願自負全責，及無條件放棄錄取資格。</FONT></P>
						<P style="MARGIN-TOP: 0px; MARGIN-BOTTOM: 0px"><FONT face="新細明體"></FONT>&nbsp;</P>
						<p style="MARGIN-TOP: 0px; MARGIN-BOTTOM: 0px" align="right"><font size="3" face="標楷體">簽名：____________(未簽名視同資格不符)</font></p>
						</FONT>
					</td>
				</tr>
			</table>
			<br>
			<P style="PAGE-BREAK-BEFORE: always"></P>
			<p align="center">
				<center><font size="5" face="標楷體">自傳</font><br>
					<br>
					<P></P>
					<table border="1" width="100%">
						<tr>
							<td style="HEIGHT: 20px" width="15%"><font size="3" face="標楷體">身分證字號</font></td>
							<td style="HEIGHT: 20px" width="10%"><font size="3" face="標楷體"><asp:label id="LB_personid2" runat="server"></asp:label></font></td>
							<td style="HEIGHT: 20px" width="15%"><font size="3" face="標楷體">姓名</font></td>
							<td style="HEIGHT: 20px" width="50%"><font size="3" face="標楷體"><asp:label id="LB_name2" runat="server"></asp:label></font></td>
						</tr>
						<tr>
							<td style="HEIGHT: 20px" width="12%"><font size="3" face="標楷體">報考類科</font></td>
							<td style="HEIGHT: 20px" width="28%"><font size="3" face="標楷體"><asp:label id="LB_title2" runat="server"></asp:label></font></td>
						</tr>
						<tr>
							<td height="800" vAlign="top" width="100%" colSpan="6"><FONT size="3" face="標楷體"><asp:label id="LB_myself" runat="server"></asp:label></FONT></td>
						</tr>
					</table>
					<br>
				</center>
			<P style="PAGE-BREAK-BEFORE: always"></P> <!--<div align="left" style="width: 898; height: 236">--><BR>
			<BR>
			<p align="left"><font size="3" face="標楷體">
					<p style="MARGIN-TOP: 0px; MARGIN-BOTTOM: 0px">
					寄件人
					<P></P>
					<p style="MARGIN-TOP: 0px; TEXT-INDENT: 25px; MARGIN-BOTTOM: 0px">地址:
						<asp:label id="LB_homezip2" runat="server"></asp:label>&nbsp;&nbsp;
						<asp:label id="LB_homeadd2" runat="server"></asp:label></p>
					<p style="MARGIN-TOP: 0px; TEXT-INDENT: 25px; MARGIN-BOTTOM: 0px">姓名:
						<asp:label id="LB_name3" runat="server"></asp:label>&nbsp;&nbsp;&nbsp;</p>
					<p style="MARGIN-TOP: 0px; TEXT-INDENT: 25px; MARGIN-BOTTOM: 0px">報考類別:
						<asp:label id="LB_title3" runat="server"></asp:label>&nbsp;&nbsp;&nbsp;</p>
					<p>
						<TABLE id="Table3" border="0" cellSpacing="1" cellPadding="1" width="625">
							<TR>
								<TD>
									<P align="right"><FONT face="新細明體"><asp:table id="Table2" runat="server"></asp:table></FONT></P>
								</TD>
							</TR>
						</TABLE>
					</p>
				</font>
			<P></P>
			<table border="1" cellSpacing="1" width="625" color="black">
				<tr>
					<td height="150" width="617">
						<p>&nbsp;&nbsp;&nbsp;</p>
						<font size="4" face="標楷體">
							<p style="TEXT-INDENT: 150px">收件人</p>
						</font><font size="5" face="標楷體">
							<p style="TEXT-INDENT: 150px">臺北大眾捷運股份有限公司人力處&nbsp;&nbsp;收</p>
						</font><font size="4" face="標楷體">
							<p style="TEXT-INDENT: 150px">10499 台北郵局第17-129號信箱</p>
						</font>
						<p>&nbsp;&nbsp;&nbsp;</p>
					</td>
				</tr>
			</table>
			<p align="left"><font size="5" face="標楷體">※請黏貼於信封封面併同相關報名資料寄出</font></p>
			<P class="noprint" align="center">
				<asp:button style="Z-INDEX: 0; FONT-SIZE: medium; FONT-WEIGHT: bold" id="Button5" class="print"
					runat="server" Text="儲存報名表"></asp:button><INPUT class="print" style="FONT-SIZE: medium; FONT-WEIGHT: bold" onclick="javascript:window.print();"
					type="button" value="列印報名表" name="btnPrint1">
				<asp:button style="Z-INDEX: 0; FONT-SIZE: medium; FONT-WEIGHT: bold" id="Button6" class="print"
					runat="server" Text="儲存繳費單"></asp:button>
				<asp:button class="print" id="Button2" style="FONT-SIZE: medium; FONT-WEIGHT: bold" runat="server"
					Text="列印繳費單"></asp:button></P>
		</form>
	</body>
</HTML>
