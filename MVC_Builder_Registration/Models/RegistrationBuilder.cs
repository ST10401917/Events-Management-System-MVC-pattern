namespace MVC_Builder_Registration.Models
{
    public class RegistrationBuilder
    {
        private Registration registration = new Registration();

        public RegistrationBuilder SetAttendee(string name) 
        {
            registration.AttendeeName = name;
            return this;
        }

        public RegistrationBuilder SetEmail(string email)
        {
            registration.AttendeeEmail = email;
            return this;
        }

        public RegistrationBuilder SetEvent(string eventName)
        {
            registration.EventName = eventName;
            return this;
        }

        public RegistrationBuilder SetDate(DateTime date)
        {
            registration.EventDate = date;
            return this;
        }

        public RegistrationBuilder SetFee(double fee)
        {
            registration.EventFee = fee;
            return this;
        }

        public Registration Build() 
        {
            return registration;
        }

    }
}
