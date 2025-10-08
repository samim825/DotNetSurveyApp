using System.Diagnostics;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SurveyApp.Models.ViewModel;
using SurveyApp.Service.Interface;

namespace SurveyApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IFormService _formService;
        private readonly IMapper _mapper;


        public HomeController(ILogger<HomeController> logger,
            IFormService formService, IMapper mapper)
        {
            _logger = logger;
            _formService = formService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var formSvcList = await _formService.GetAllFormsAsync();
            var formViewModelList = _mapper.Map<IEnumerable<FormViewModel>>(formSvcList);
            //return Ok(formViewModelList);
            return View(formViewModelList);
        }

        public IActionResult Privacy()
        {
            return View();
        }

    }
}
