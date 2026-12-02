using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC02.Contexts;
using MVC02.Entities;
using MVC02.Repositories;
using MVC02.RepositoriesContracts;
using MVC02.ViewModels.PlansViewModels;

namespace MVC02.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        //private PlanRepository planRepository = new PlanRepository();
        //GymDbContext DbContext = new GymDbContext();
        //private IPlanRepository planRepository = new PlanRepository();

        public PlanController(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }



        public async Task<IActionResult> Index(CancellationToken ct)
        {
            //IPlanRepository planRepository = planRepository;
            var plans = await _planRepository.GetAllAsync(ct);
            var planViewModel = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive

            });

            return View(planViewModel);
        }
        public IActionResult IndexTest()
        {
            return View();

            // return View ("Test");

            // return View ("Test", new Member(){Id =1});

            // return View ( new Member() {Id =1} );
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "Plan cannot be updated because either doesnt exist or not active";
                return RedirectToAction(nameof(Index));

            }
            var hasActiveMemberships = await _membershipRepository.AnyAsync(m=>m.PlanId==id && m.EndDate > DateTime.Now, ct);
            if(hasActiveMemberships)
            {
                TempData["ErrorMessage"] = "Plan cannot be updated because it has active memeberships";
                return RedirectToAction(nameof(Index));
            }
            var planToUpdate = new UpdatePlanViewModel
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };

            return View(planToUpdate);


        }
        [ValidateAntiForgeryToken] //Action Filter

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute]int id, UpdatePlanViewModel Updatedplan, CancellationToken ct)
        {
            if(!ModelState.IsValid)
            {
                return (View(Updatedplan));
            }
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "Plan cannot be updated because either doesnt exist or not active";
                return RedirectToAction(nameof(Index));

            }
            var hasActiveMemberships = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (hasActiveMemberships)
            {
                TempData["ErrorMessage"] = "Plan cannot be updated because it has active memeberships";
                return RedirectToAction(nameof(Index));
            }

            plan.Price = Updatedplan.Price;
            plan.DurationDays = Updatedplan.DurationDays;
            plan.Description = Updatedplan.Description;

            plan.UpdatedAt = DateTime.Now;
            var result = await _planRepository.UpdateAsync(ct)>0;
            if(result)
            {
                TempData["SuccessMessage"] = "Plan updated successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError("", "Failed to update plan");
                return View(Updatedplan);
            }


        }


        #region Temp Data

        //Transfer Extra Infromation from Controller to View
        // But if theere is a redirection [ TempData will live] with its value
        // Stored in Cookie / Session

        //Send success message / Error Message

        // TempData[key]=value
        //Redirect To another request

        //Once is read by View : Data erased [key-value]

        //.Peek () read key-value with removing it -
        //Keep key-value is kept to the next request [once happen key-value erased]

        #endregion
    }
}
