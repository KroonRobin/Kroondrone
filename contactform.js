const form = document.getElementById("contact-form");
const statusMessage = document.getElementById("status-message");

if (form){
    emailjs.init("EzAW-6uP0EmhW4qRW");
        form.addEventListener("submit", function(event){
        event.preventDefault(); //stops page refreshing on submit

        statusMessage.textContent = "Bezig met verzenden...";

        emailjs.sendForm("service_clgkbil", "template_v4w9kb3", form)
        .then(function(){
            statusMessage.textContent = "Bericht succesvol verzonden!";
            form.reset(); // Reset the form after successful submission
        })
        .catch(function(error){
            statusMessage.textContent = "Er is iets fout gegaan, probeer het opnieuw.";
            console.error("EmailJS error:", error);
        });
    });
}