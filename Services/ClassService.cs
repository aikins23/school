using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using kingdom_Preparatory_School_Management_System.Common;
using kingdom_Preparatory_School_Management_System.Data;

namespace kingdom_Preparatory_School_Management_System.Services
{
    public class ClassService
    {
        private readonly IClassRepository _repository;

        public ClassService(IClassRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public async Task InitializeAsync()
        {
            await _repository.EnsureTableExistsAsync();
        }

        public async Task<DataTable> GetClassesTableAsync()
        {
            return await _repository.GetAllClassesTableAsync();
        }

        public async Task<ServiceResult> SaveClassAsync(Models.ClassConfig config)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(config.ClassName)) return ServiceResult.Failure("Class name is required.");
                if (config.TuitionFee < 0) return ServiceResult.Failure("Tuition fee cannot be negative.");

                bool success = await _repository.SaveClassAsync(config);
                return success 
                    ? ServiceResult.Ok("Class configuration saved successfully.") 
                    : ServiceResult.Failure("Failed to save class configuration.");
            }
            catch (Exception ex)
            {
                return ServiceResult.Failure("Error saving class: " + ex.Message);
            }
        }

        public async Task<ServiceResult> DeleteClassAsync(string className)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(className)) return ServiceResult.Failure("Class name is required.");
                bool success = await _repository.DeleteClassAsync(className);
                return success 
                    ? ServiceResult.Ok("Class configuration deleted successfully.") 
                    : ServiceResult.Failure("Failed to delete class configuration.");
            }
            catch (Exception ex)
            {
                return ServiceResult.Failure("Error deleting class: " + ex.Message);
            }
        }

        public async Task<Models.ClassConfig> GetClassAsync(string className)
        {
            return await _repository.GetByClassNameAsync(className);
        }
    }
}
