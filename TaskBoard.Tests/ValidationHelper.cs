using System.ComponentModel.DataAnnotations;

namespace TaskBoard.Tests
{
    public static class ValidationHelper
    {
        public static IList<ValidationResult> Validate(object model)
        {
            var ctx = new ValidationContext(model);
            var results = new List<ValidationResult>();
            Validator.TryValidateObject(model, ctx, results, validateAllProperties: true);
            return results;
        }
    }
}
