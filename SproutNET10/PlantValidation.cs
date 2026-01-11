namespace SproutNET10;

public class PlantValidation
{
    // Flags
    public int ValidatedUntilStep { get; set; } = 0;
    public bool IsNameInvalid { get; set; }
    public bool IsTypeInvalid { get; set; }
    public bool IsDescriptionInvalid { get; set; }
    public bool IsIntervalInvalid { get; set; }
    public bool IsConsentInvalid { get; set; }
    
    public bool ValidateStep(int step, string name, string type, string description, int interval, bool isChecked)
    {
        if (step > ValidatedUntilStep) 
            ValidatedUntilStep = step;
        
        // Reset all flags first
        IsNameInvalid = false;
        IsTypeInvalid = false;
        IsIntervalInvalid = false;
        IsDescriptionInvalid = false;
        IsConsentInvalid = false;

        if (step == 1)
        {
            IsNameInvalid = string.IsNullOrWhiteSpace(name) || name.Length < 2 || name.Length > 25;
            IsTypeInvalid = string.IsNullOrWhiteSpace(type) || type.Length < 2 || type.Length > 25;
            
            if (!string.IsNullOrEmpty(description))
            {
                IsDescriptionInvalid = description.Length > 100;
            }
            
            return !IsNameInvalid && !IsTypeInvalid;
        }

        if (step == 3)
        {
            IsIntervalInvalid = interval <= 0 || interval > 365;
            IsConsentInvalid = !isChecked;
            return !IsIntervalInvalid && !IsConsentInvalid;
        }

        return true; 
    }
    
    public void Reset()
    {
        IsNameInvalid = false;
        IsTypeInvalid = false;
        IsDescriptionInvalid = false;
        IsIntervalInvalid = false;
        ValidatedUntilStep = 0;
        IsConsentInvalid = false;
    }
}