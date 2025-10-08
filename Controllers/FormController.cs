using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SurveyApp.Domain;
using SurveyApp.Models.ViewModel;
using SurveyApp.Service.Interface; 


namespace SurveyApp.Controllers
{
    public class FormController : Controller
    {
        private readonly ILogger<FormController> _logger;
        private readonly IFormService _formService;
        private readonly IMapper _mapper;

        public FormController(IFormService formService,
            IMapper mapper, ILogger<FormController> logger)
        {
            _formService = formService;
            _mapper = mapper;
            _logger = logger;
        }

        public IActionResult Create()
        {
            ViewBag.IsEdit = false;

            return View("Create", new FormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(FormViewModel model)
        {
            //if (!ModelState.IsValid)
            //{
            //    return View(model);
            //}

            var formSvc = _mapper.Map<FormSvc>(model);
            _formService.SaveFormAsync(formSvc);


            // Redirect to a confirmation or list page  
            return RedirectToAction("Index", "Home");
        }

        public ActionResult<IEnumerable<FormViewModel>> GetAll()
        {
            var formSvcList = _formService.GetAllFormsAsync();
            var formViewModelList = _mapper.Map<IEnumerable<FormViewModel>>(formSvcList);
            return Ok(formViewModelList);
        }

        public async Task<ActionResult<FormViewModel>> Get(int id)
        {
            var formSvc = await _formService.GetFormByIdAsync(id);
            var formViewModel = _mapper.Map<FormViewModel>(formSvc);
            return Ok(formViewModel);
        }

        public IActionResult Details(int id)
        {
            return View();
        }

        public async Task<IActionResult> Edit(int id)
        {
            var form = await _formService.GetFormByIdAsync(id);
            if (form == null) return NotFound();

            var model = _mapper.Map<FormViewModel>(form);

            ViewBag.IsEdit = true;
            return View("Create", model);
        }

        public IActionResult Delete(int id)
        {
            return View();
        }
    }
}
