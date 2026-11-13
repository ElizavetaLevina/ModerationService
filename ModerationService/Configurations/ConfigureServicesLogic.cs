using ModerationService.BLL.Interfaces;
using ModerationService.BLL.Logics;
using ModerationService.DAL.Repositories;
using ModerationService.DAL.UnitOfWork;
using ModerationService.HostedServices;
using ModerationService.Options;
using CommentModerationConsumerLogic = ModerationService.BLL.Logics.CommentModerationConsumerLogic;

namespace ModerationService.Configurations
{
    /// <summary>
    /// Конфигурация бизнес-логики, репозиториев и внешних сервисов
    /// </summary>
	public static class ConfigureServicesLogic
	{
        /// <summary>
        /// Регистрирует репозитории, логику и внешние сервисы
        /// </summary>
        /// <param name="services">Коллекция сервисов</param>
        /// <param name="configuration">Конфигурация приложения</param>
		public static void ConfigureServices(IServiceCollection services, ConfigurationManager configuration)
		{
            services.AddHttpClient(); 
            
            //Фоновые сервисы
			services.AddHostedService<PostModerationResultsPublisherService>();
            services.AddHostedService<ProcessedMessagesCleanupService>();
            services.AddHostedService<ErrorQueueMonitorService>();
            services.AddHostedService<ModerationConsumerService>();
            services.AddHostedService<CommentModerationResultsPublisherService>();

			// Репозитории
			services.AddScoped<IPostModerationResultsRepository, PostModerationResultsRepository>();
			services.AddScoped<IPostProcessedMessageRepository, PostProcessedMessageRepository>();
            services.AddScoped<ICommentModerationResultsRepository, CommentModerationResultsRepository>();
			services.AddScoped<IUnitOfWork, UnitOfWork>();

			// Бизнес-логика
			services.AddScoped<IPostModerationResultsPublisherLogic, PostModerationResultsPublisherLogic>();
			services.AddScoped<IModerationLogic, ModerationLogic>();
			services.AddScoped<IPostProcessedMessageLogic, PostProcessedMessageLogic>();
            services.AddScoped<ICommentModerationConsumerLogic, CommentModerationConsumerLogic>();
            services.AddScoped<ICommentModerationResultsPublisherLogic, CommentModerationResultsPublisherLogic>();

            // Options
            services.Configure<PostModerationResultsPublisherOptions>(configuration.GetSection(PostModerationResultsPublisherOptions.SectionName));
            services.Configure<ProcessedMessagesCleanupOptions>(configuration.GetSection(ProcessedMessagesCleanupOptions.SectionName));
            services.Configure<ErrorQueueMonitorOptions>(configuration.GetSection(ErrorQueueMonitorOptions.SectionName));
            services.Configure<TopicsOptions>(configuration.GetSection(TopicsOptions.SectionName));
            services.Configure<CommentModerationConsumerOptions>(
	            configuration.GetSection(CommentModerationConsumerOptions.SectionName));
            services.Configure<CommentModerationResultsPublisherOptions>(
	            configuration.GetSection(CommentModerationResultsPublisherOptions.SectionName));
		}
	}
}
