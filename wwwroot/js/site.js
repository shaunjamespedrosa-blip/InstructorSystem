$(document).ready(function () {

    // LOGIN VALIDATION AND ALERTS
    $("#loginButton").click(function (event) {
        let username = $("#loginUsername").val().trim();
        let password = $("#loginPassword").val();

        if (username === "" || password === "") {
            event.preventDefault();
            alert("Please enter your instructor ID/email and password.");
        }
    });

    // REGISTRATION VALIDATION AND ALERTS
    $("#registerButton").click(function (event) {
        let username = $("#registerUsername").val().trim();
        let firstName = $("#firstName").val().trim();
        let lastName = $("#lastName").val().trim();
        let email = $("#email").val().trim();
        let password = $("#pwd").val();
        let confirmPassword = $("#confirmPwd").val();

        if (
            username === "" ||
            firstName === "" ||
            lastName === "" ||
            email === "" ||
            password === "" ||
            confirmPassword === ""
        ) {
            event.preventDefault();
            alert("Please complete all required fields.");
            return;
        }

        if (password.length < 6) {
            event.preventDefault();
            alert("Password must be at least 6 characters long.");
            return;
        }

        if (password !== confirmPassword) {
            event.preventDefault();
            alert("Password and confirm password do not match.");
            return;
        }

        let confirmation = confirm(
            "Are you sure you want to register this instructor?"
        );

        if (!confirmation) {
            event.preventDefault();
            alert("Registration cancelled.");
        }
    });

    // INPUT FOCUS AND BLUR EFFECT
    $(".form-control").on("focus", function () {
        $(this).css("border-color", "#003366");
    });

    $(".form-control").on("blur", function () {
        $(this).css("border-color", "#cccccc");
    });
});