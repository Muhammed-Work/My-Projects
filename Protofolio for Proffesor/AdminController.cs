using System.Diagnostics;
using instute.Models;
using System.Xml;
using instute.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using instute.Models;
using System.Security.Cryptography;
using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc;

namespace instute.Controllers
{
	public class AdminController : Controller
	{
		private readonly ILogger<AdminController> _logger;
		private IWebHostEnvironment Environment;
		public AdminController(ILogger<AdminController> logger, IWebHostEnvironment environment)
		{
			_logger = logger;
			Environment = environment;
		}

		public IActionResult Index()
		{
			return View();

		}
		public	IActionResult IndexCertificate()
		{
			List<CertificatesView> certificates = new List<CertificatesView>();
			XmlDocument doc = new XmlDocument();
			doc.Load(string.Concat(this.Environment.WebRootPath, "/Certificates.xml"));
			foreach (XmlNode node in doc.SelectNodes("/Certificates/Certificate"))
			{
				CertificatesView certificatesView = new CertificatesView();

				certificatesView.Id = int.Parse(node["Id"].InnerText);
				certificatesView.CertificteName = node["CertifivateName"].InnerText;
				certificatesView.Descripition = node["CertificateDescription"].InnerText;
				certificatesView.Type = node["Type"].InnerText;
				certificatesView.Image = node["Image"].InnerText;
				//certificate.Data = Convert.ToByte[](node["Data"].Value);

				//certificatesView.ContentType = node["ContentType"].InnerText;
				certificates.Add(certificatesView);
			}
			return View(certificates.ToList());
		}
		public IActionResult CreateCertificate()
		{
			return View();
		}
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> CreateCertificate([Bind("Id,CertificteName,Descripition,Type,file")]
		CertificatesView certificatesView, IFormFile file)
		{

			//string NN = _httpContextAccessor.HttpContext.User.Identity.Name;
			//long uID = _context.Users.ToList().Where(x => x.Email == NN).Single().Id;
			//User user1 = await _context.Users.FindAsync(uID);


			if (file == null || file.Length == 0)
			{
				return BadRequest("No file selected");
			}
			var imageData = new byte[file.Length];
			await file.OpenReadStream().ReadAsync(imageData, 0, (int)file.Length);
			string a = file.Name;
			string b = file.ContentType;



			XmlDocument doc = new XmlDocument();
			doc.Load(string.Concat(this.Environment.WebRootPath, "/Certificates.xml"));
			foreach (XmlNode node in doc.SelectNodes("/Certificates/Certificate"))
			{

				certificatesView.Id = int.Parse(node["Id"].InnerText);
			}


			XDocument xmlDoc = XDocument.Load(string.Concat(this.Environment.WebRootPath, "/Certificates.xml"));


			xmlDoc.Element("Certificates").Add(new XElement("Certificate", new XElement("Id", certificatesView.Id + 1), new XElement("CertifivateName", certificatesView.CertificteName),
				new XElement("CertificateDescription", certificatesView.Descripition),
				new XElement("Type", certificatesView.Type),

				new XElement("Data", imageData.ToString()),
		new XElement("ContentType", file.ContentType)

				));

			xmlDoc.Save(string.Concat(this.Environment.WebRootPath, "/Certificates.xml"));
			return RedirectToAction(nameof(Index));



		}
		
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> EditCertificate([Bind("Id")] int Id)
		{

			CertificatesView certificatesView = new CertificatesView();
			certificatesView.Id = Id;
 
			return RedirectToAction("EditCertificate", certificatesView);

		}
		public IActionResult EditCertificate()
		{
			return View();
		}
		public async Task <IActionResult> EdittCertificate([Bind("Id")] int Id)
		{
			CertificatesView certificatesView = new CertificatesView();
			certificatesView.Id = Id;

			return View(certificatesView);
		}


		[HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult UpdateCertificate([Bind("Id,CertificteName,Descripition,Type,file")] CertificatesView certificatesView, IFormFile file)
		{

			XmlDocument doc = new XmlDocument();
			doc.Load(string.Concat(this.Environment.WebRootPath, "/Certificates.xml"));
			foreach (XmlNode node in doc.SelectNodes("/Certificates/Certificate"))
			{
				if (certificatesView.Id == int.Parse(node["Id"].InnerText))
				{
 					node["CertifivateName"].InnerText = certificatesView.CertificteName;
					node["CertificateDescription"].InnerText = certificatesView.Descripition;
					node["Type"].InnerText = certificatesView.Type;
					node["Image"].InnerText = certificatesView.Image;
					//certificate.Data = Convert.ToByte[](node["Data"].Value);

					node["ContentType"].InnerText = certificatesView.ContentType;
					doc.Save(string.Concat(this.Environment.WebRootPath, "/Certificates.xml"));
 
					return RedirectToAction("IndexCertificate");
				}


			}
			return RedirectToAction("IndexCertificate");

		}
		public IActionResult AddInformationToCertificate()
		{
			var model = new CertificateView2();
			model.Cerificates = new List<SelectListItem>();
			XmlDocument doc = new XmlDocument();
			doc.Load(string.Concat(this.Environment.WebRootPath, "/Certificates.xml"));
			foreach (XmlNode node in doc.SelectNodes("/Certificates/Certificate"))
			{
				 
				model.Cerificates.Add(new SelectListItem { Text = node["CertifivateName"].InnerText, Value = node["Id"].InnerText });

			}


			return View(model);
		}
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> a([Bind("EventMembers")] ProjectModels projectModels)
		{
			return View();

		}




		[HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult AddInformationToCertificate([Bind ("CertificateId,CertificateName,Image,DescriptionOfTheCertificate," +
			"DescriptionOfTheCertificate2,NumberOfSessions,PriceSession,RegistrationTerms,TG," +
            "S,level,WhatWillYouLearn,TheBenefits,Advantagess,LanguageUses,TrainerName")] CertificateView2 certificateView)
		{
			XmlDocument doc = new XmlDocument();
			doc.Load(string.Concat(this.Environment.WebRootPath, "/Certificate.xml"));
 			XDocument xmlDoc = XDocument.Load(string.Concat(this.Environment.WebRootPath, "/Certificate.xml"));
 			
			xmlDoc.Element("Certificates").Add(new XElement("Certificate", new XElement("Id", certificateView.CertificateId), new XElement("CertificateName", certificateView.CertificateName),
				new XElement("DescriptionOfTheCertificate", certificateView.DescriptionOfTheCertificate),
				new XElement("DescriptionOfTheCertificate2", certificateView.DescriptionOfTheCertificate),
				new XElement("PerSession", certificateView.NumberOfSessions),
				new XElement("Image",1),
				new XElement("WhatWillYouLearn",
				new XElement("Axis", new XElement ("Number", 1), new XElement("Name",certificateView.WhatWillYouLearn)
				)),
 				new XElement("PriceSession", certificateView.PriceSession),

				new XElement("CertificationRequirements", certificateView.RegistrationTerms),
								new XElement("TargetGroup", certificateView.TG),
								new XElement("Levels", new XElement("Level", new XElement("Name", certificateView.level), new XElement("TheCondition", certificateView.TheCondition))),

								new XElement("Trainers", new XElement("Trainer",new XElement ("Name", certificateView.TrainerName2), new XElement("Specialization", certificateView.S))),
								new XElement("LanguageUses", new XElement("Use", new XElement("Number", 1), new XElement("Name", certificateView.LanUse))),
								new XElement("TheBenefits", new XElement("Benefit", new XElement("Number", 1), new XElement("Name", certificateView.Benefits))),
								new XElement("Advantages", new XElement("Feature", new XElement("Number", 1), new XElement("Name", certificateView.Advantages)))



				));

			xmlDoc.Save(string.Concat(this.Environment.WebRootPath, "/Certificate.xml"));

			XmlDocument doc2 = new XmlDocument();
			doc2.Load(string.Concat(this.Environment.WebRootPath, "/Certificate.xml"));
			XDocument xmlDoc2 = XDocument.Load(string.Concat(this.Environment.WebRootPath, "/Certificate.xml"));
			foreach (XmlNode node in doc2.SelectNodes("/Certificates/Certificate"))
			{
				if (certificateView.Id == int.Parse(node["Id"].InnerText))
				{

					XmlNode StudentRecordsNode = doc2.CreateElement("StudentRecords");
					doc2.DocumentElement.AppendChild(StudentRecordsNode);

					XmlNode StudentRecordNode = doc2.CreateElement("StudentRecord");

					StudentRecordsNode.AppendChild(StudentRecordNode);
					foreach (var i in certificateView.WhatWillYouLearn)
					{
						XmlNode StudentNameNode = doc2.CreateElement("StudentName");

						StudentNameNode.AppendChild(doc2.CreateTextNode(i.ItemNameWhatWillLearn));
						StudentRecordsNode.AppendChild(StudentNameNode);
					}

				}
			}


			xmlDoc2.Save(string.Concat(this.Environment.WebRootPath, "/Certificate.xml"));

			return RedirectToAction(nameof(Index));


		}
		public IActionResult EditInformationCertificate()
		{
			return View();
		}
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> EditInformationCertificate([Bind("Id")] int Id)
		{
 			XmlDocument doc = new XmlDocument();
			doc.Load(string.Concat(this.Environment.WebRootPath, "/Certificate.xml"));
			foreach (XmlNode node in doc.SelectNodes("/Certificates/Certificate"))
			{
				//certificate.LanguageUsesName = node["LanguageUses/Name"].InnerText;
				if (int.Parse(node["Id"].InnerText) == Id)
				{
					return View(Id);
				}
			}

			return View(NotFound);
		}
		[HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult UpdateInformationCertificatee([Bind ("CertificateId,CertificateName,Image,DescriptionOfTheCertificate," +
			"DescriptionOfTheCertificate2,NumberOfSessions,LanUse,PriceSession,RegistrationTerms,TG," +
			"S,TrainerName2,WhatLearn,Benefits,Advantages,level,TheCondition")] CertificateView2 certificateView)
		{
			XmlDocument doc = new XmlDocument();
			doc.Load(string.Concat(this.Environment.WebRootPath, "/Certificate.xml"));


			XDocument xmlDoc = XDocument.Load(string.Concat(this.Environment.WebRootPath, "/Certificate.xml"));
			foreach (XmlNode node in doc.SelectNodes("/Certificates/Certificate"))
			{
				//certificate.LanguageUsesName = node["LanguageUses/Name"].InnerText;
				if (int.Parse(node["Id"].InnerText) == certificateView.Id)
				{
					node["CertificateName"].InnerText = certificateView.CertificateName;
 					node["DescriptionOfTheCertificate"].InnerText = certificateView.DescriptionOfTheCertificate;
					node["DescriptionOfTheCertificate2"].InnerText = certificateView.DescriptionOfTheCertificate2;
					node["PerSession"].InnerText = certificateView.NumberOfSessions.ToString();
					node["Image"].InnerText = certificateView.Image;
					node["CertificationRequirements"].InnerText = certificateView.RegistrationTerms;

					node["TargetGroup"].InnerText = certificateView.TG;

					node["PriceSession"].InnerText = certificateView.PriceSession.ToString();
 					XmlNodeList WhatWillYouLearn = node.SelectNodes("WhatWillYouLearn/Axis/Name");

					 
				    foreach (XmlNode node4 in WhatWillYouLearn)
					{
						node4.Value = null;
 					}

					foreach (XmlNode node4 in WhatWillYouLearn)
					{
						node4.Value = certificateView.WhatLearn;
					}

					xmlDoc.Save(string.Concat(this.Environment.WebRootPath, "/Certificate.xml"));


				}
			}
			return View();

		}

		private IActionResult View(Func<NotFoundResult> notFound)
		{
			throw new NotImplementedException();
		}
	}

	 

}

