using Bulky.DataAccess.Repository.IRepository;
using Bulky.Models;
using Bulky.Models.ViewModels;
using Bulky.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks.Dataflow;

namespace BulkyWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    //[Authorize(Roles = SD.Role_Admin)]
    public class CompanyController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public CompanyController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
            List<Company> listCompanys = _unitOfWork.CompanyRepository.GetAll().ToList();            
            return View(listCompanys);
        }
        public IActionResult UpsertCompany(int? id)
        {            
            if(id == null || id == 0)
            {
                //Create
                return View(new Company());
            }
            else
            {
                // update
                Company company = _unitOfWork.CompanyRepository.Get(x => x.CompanyId == id);
                return View(company);
            }
        }
        [HttpPost]
        public IActionResult UpsertCompany(Company company)
        {
            if (ModelState.IsValid)
            {
                
                if (company.CompanyId == 0)
                {
                    _unitOfWork.CompanyRepository.Add(company);
                }
                else
                {
                    _unitOfWork.CompanyRepository.Update(company);
                }
                _unitOfWork.Save();
                TempData["success"] = "Company created successfully";
                return RedirectToAction("Index", "Company");
            }
            else
            {              
                return View(company);
            }
        }
        #region API Calls
        [HttpGet]
        public IActionResult GetAll()
        {
            List<Company> listCompanys = _unitOfWork.CompanyRepository.GetAll().ToList();
            return Json(new {data = listCompanys});
        }
        [HttpDelete]
        public IActionResult Delete(int? id)
        {
            Company? companyToBeDeleted = _unitOfWork.CompanyRepository.Get(x => x.CompanyId == id);
            if (companyToBeDeleted == null)
            {
                return Json(new { success = false, message = "Error while deleting" });
            }            
            _unitOfWork.CompanyRepository.Remove(companyToBeDeleted);
            _unitOfWork.Save();

            return Json(new { success = true, message = "Deleted Successfully" });
        }
        #endregion
    }
}
