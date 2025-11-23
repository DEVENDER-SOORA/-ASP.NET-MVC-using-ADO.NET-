using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(LoginModel obj)
        {
            if (ModelState.IsValid)
            {
                LoginRepository s = new LoginRepository();
                s.AddUser(obj);
                return RedirectToAction("Read");
            }
            return View();
        }
        public ActionResult Success()
        {
            return View();
        }
        public ActionResult Read()
        {
            LoginRepository s = new LoginRepository();
            ModelState.Clear();
            return View(s.GetAll());
        }
        public ActionResult Edit(int Id)
        {
            LoginRepository obj = new LoginRepository();
            return View(obj.GetAll().Find(x => x.UserId == Id));
        }
        [HttpPost]
        public ActionResult Edit(int Id, LoginModel obj)
        {
            if (ModelState.IsValid)
            {
                LoginRepository obj1 = new LoginRepository();
                obj1.Update(obj);
                return RedirectToAction("Read");
            }
            return View();
        }
        public ActionResult Delete(int Id)
        {
            if (ModelState.IsValid)
            {
                LoginRepository s = new LoginRepository();
                s.Delete(Id);
                return RedirectToAction("Read");
            }
            return View();
        }
        public ActionResult LoginCheck()
        {
            return View();
        }
        [HttpPost]
        public ActionResult LoginCheck(LoginModel obj)
        {
            if (ModelState.IsValid)
            {
                LoginRepository s = new LoginRepository();
                if (s.CheckUser(obj.UserName, obj.Password))
                {
                    return RedirectToAction("Success");

                }
                else
                {
                    ViewBag.Message = "Invalied UserName or Password";
                    return View();
                }
            }
            return View();
        }
        public ActionResult Logout()
        {
            return RedirectToAction("LoginCheck");
        }
        
    }
}