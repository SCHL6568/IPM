<%@ Page Title="" Language="C#" MasterPageFile="~/Master/WebIPM.Master" AutoEventWireup="true" CodeBehind="BloodDonation.aspx.cs" Inherits="WebIPM.CFPT.BloodDonation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <title>MasterPage</title>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <link rel="stylesheet" href="css/bootstrap.min.css">
    <link rel="stylesheet" href="css/style.css">
    <script src="js/jquery.min.js"></script>
    <script src="js/popper.min.js"></script>
    <script src="js/bootstrap.min.js"></script>
    <style>
        .checkbox_width {
            transform: scale(1.2);
            margin-right: 3px;
            position: relative;
            top: 1px;
            margin-left: 5px;
        }
        .custom-checkbox {
    margin-right: 10px; /* Adjust the space between the checkbox and text */
}
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
       <asp:UpdatePanel ID="pnlMaster" runat="server">
         <ContentTemplate>
             <div style="text-align:center;">
             <asp:Label ID="lblalert" runat="server" Style="color:forestgreen;"></asp:Label>
                 </div>
    <div class="container shadow_web con_top">    
        <div class="container">
             <div style="height: 10px"></div>
                    <div style="padding: 13px 1px">
                        <span class="text-danger mt-3" style="font-size: 22px; font-weight: 500">Blood Donation Camp</span>

                        <span style="margin-left: 10%;"  id="divChkHide" runat="server">
                            <asp:CheckBox ID="chkconfirm1" runat="server" AutoPostBack="true"
                                CssClass="form-check-input checkbox_width custom-checkbox" OnCheckedChanged="chkconfirm1_CheckedChanged"
                                Text="YES! I want to donate Blood, Please register me." /></span>
                        <span runat="server" visible="false" id="spanbtn">
                            <asp:Button ID="btnRegi" OnClick="btnsubmit_Click" runat="server" Text="Register" class="btn btn-danger btn-sm ml-2" /></span>
                    </div>
            <p>
                We are pleased to announce that, IIC Technologies is conducting Blood Donation Camp on May 17, 2025
	            as part of our social welfare programme. Please participate generously and make this event success.
            </p>

            <header class="bg-danger text-white text-center py-4 mt-4">
                <div class="container">
                    <h1 class="display-4">Donate Blood, Save Lives</h1>
                    <p class="lead">
                        There is no substitute for human blood. When you donate blood, you actually bring smile in many lives.
	                    Make your community a safer and lively place by donating blood for a noble cause
                    </p>

                </div>
            </header>

            <section class="py-5 bg-light">
                <div class="container">
                    <h2 class="text-center text-danger mb-4">Who Needs Your Blood?</h2>
                    <div class="row g-4">
                        <div class="col-md-4">
                            <div class="card h-100 text-center">
                                <div class="card-body">
                                    <img src="https://img.icons8.com/color/96/surgery.png" alt="Surgery">
                                    <h5 class="card-title mt-3">Surgery Patients</h5>
                                    <p class="card-text">People undergoing operations often need blood transfusions.</p>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-4">
                            <div class="card h-100 text-center">
                                <div class="card-body">
                                    <img src="https://img.icons8.com/color/96/cancer-ribbon.png" alt="Cancer Patients">
                                    <h5 class="card-title mt-3">Cancer Patients</h5>
                                    <p class="card-text">Cancer treatments reduce blood count, requiring frequent donations.</p>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-4">
                            <div class="card h-100 text-center">
                                <div class="card-body">
                                    <img src="https://img.icons8.com/color/96/pregnant.png" alt="Childbirth">
                                    <h5 class="card-title mt-3">Mothers in Labor</h5>
                                    <p class="card-text">Complications during childbirth can cause severe blood loss.</p>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </section>
            <section>
                <h5 class="mt-4">Who can donate blood?</h5>
                <p>Some basic health conditions have to be met by donors:</p>
                <p>Donor should :</p>
                <ul>
                    <li>Be above 18 years and below 60 years of age.</li>
                    <li>Have a hemoglobin count that is not less than 12.5 g/dl</li>
                    <li>Weigh not less than 45 kgs</li>
                    <li>Have normal body temperature at the time of donation</li>
                    <li>Have normal BP at the time of donation</li>
                    <li>Should be free of any disease at the time of donation</li>
                </ul>
                <h5 class="mt-4">How much blood is taken at the time of donation? How soon does the body make good this loss?</h5>
                <ul>
                    <li>Only 350 ml of blood is taken at the time of donation.
                        An average person has 5-6 litres of blood in the body.

                        In terms of volume the loss is corrected in 24-48 hours by the body.
                        The red cell count is corrected in about 56 days.</li>

                    <li>Every 2-seconds, someone in the country is in need of blood.
                        Every year our nation requires about 4 Crore units of blood, out of which only a meager 5 Lakh units of blood are available.</li>
                    <li>which is dedicated to the cause of connecting those with a heart and those who need a life.
                        It’s just a myth that you lose blood when you donate. The fact is only 350 ml of blood is taken at the time of donation.</li>

                    <li>An average person has 5-6 litres of blood in his/her body. Blood donation hardly makes a difference in terms of health 
                        to the donor, but it can help save the life of a patient. In fact donating blood periodically 
                        actually creates replenished blood, which by itself is healthy for the human system.</li>
                    <li>With so much awareness on the importance of blood, as a citizen of a developing country and as a human 
                        being whose donation can serve to be a life-giver, its essential that each one of us vows to periodically
                        go in for blood donation and help save precious lives.  </li>
            </section>
            <section class=" bg-light text-center py-4 mt-4" runat="server" id="divchk">
                <div class="form-check">
                   <%-- <input class="form-check-input checkbox_width" type="checkbox" id="chkconfm" runat="server" name="" value="" />
                    <label class="form-check-label">YES! I want to donate Blood, Please register me.</label>--%>
                    <asp:CheckBox ID="chkconfirm" runat="server" AutoPostBack="true" OnCheckedChanged="chkconfirm_CheckedChanged" CssClass="form-check-input checkbox_width custom-checkbox" 
                        Text="YES! I want to donate Blood, Please register me." />

                </div>

            </section>
            <section>
                <div class="col-sm-12 text-center mt-4" id="divsub" runat="server" visible="false">
                 <%--   <button type="submit" class="btn btn-danger ml-2">Click here to register</button>--%>
                    <asp:Button ID="btnsubmit" OnClick="btnsubmit_Click" runat="server" text="Click here to register" class="btn btn-danger ml-2" />
                </div>
            </section>

        </div>

        <!--  footer-start  ---->
        <div class="row p-2 mt-3" style="color: #fff">
           
        </div>
    </div>
     </ContentTemplate>
</asp:UpdatePanel>
</asp:Content>
