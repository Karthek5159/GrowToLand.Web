function setupPasswordToggle(buttonId, inputId) {

    const button = document.getElementById(buttonId);
    const input = document.getElementById(inputId);

    if (!button || !input) return;

    button.addEventListener("click", function () {

        if (input.type === "password") {

            input.type = "text";
            button.innerHTML = '<i class="bi bi-eye-slash"></i>';

        } else {

            input.type = "password";
            button.innerHTML = '<i class="bi bi-eye"></i>';

        }

    });

}

setupPasswordToggle("toggleLoginPassword", "loginPassword");
setupPasswordToggle("toggleRegisterPassword", "registerPassword");
setupPasswordToggle("toggleConfirmPassword", "confirmPassword");

const password = document.getElementById("registerPassword");
const confirmPassword = document.getElementById("confirmPassword");

if(password){

password.addEventListener("keyup",validatePassword);

}

if(confirmPassword){

confirmPassword.addEventListener("keyup",checkPasswordMatch);

}

function validatePassword(){

const value=password.value;

const length=value.length>=8;
const upper=/[A-Z]/.test(value);
const lower=/[a-z]/.test(value);
const number=/[0-9]/.test(value);
const special=/[^A-Za-z0-9]/.test(value);

updateRule("ruleLength",length);
updateRule("ruleUpper",upper);
updateRule("ruleLower",lower);
updateRule("ruleNumber",number);
updateRule("ruleSpecial",special);

let score=0;

if(length)score++;
if(upper)score++;
if(lower)score++;
if(number)score++;
if(special)score++;

const strength=document.getElementById("passwordStrength");

strength.className="mt-2 d-block fw-bold";

if(score<=2){

strength.innerHTML="Password Strength : Weak";
strength.classList.add("strength-weak");

}
else if(score<=4){

strength.innerHTML="Password Strength : Medium";
strength.classList.add("strength-medium");

}
else{

strength.innerHTML="Password Strength : Strong";
strength.classList.add("strength-strong");

}

checkPasswordMatch();

}

function updateRule(id,valid){

const item=document.getElementById(id);

if(valid){

item.classList.add("rule-valid");
item.classList.remove("rule-invalid");
item.innerHTML="✅ "+item.textContent.replace("❌ ","").replace("✅ ","");

}
else{

item.classList.add("rule-invalid");
item.classList.remove("rule-valid");
item.innerHTML="❌ "+item.textContent.replace("❌ ","").replace("✅ ","");

}

}

function checkPasswordMatch(){

const message=document.getElementById("passwordMatch");

if(!message)return;

if(confirmPassword.value===""){

message.innerHTML="";
return;

}

if(password.value===confirmPassword.value){

message.innerHTML="✅ Passwords match";
message.className="match-success fw-bold mt-2 d-block";

}
else{

message.innerHTML="❌ Passwords do not match";
message.className="match-error fw-bold mt-2 d-block";

}

}

/* ---------- Profile Image Preview ---------- */

const profileImage = document.getElementById("profileImage");

if (profileImage) {

    profileImage.addEventListener("change", function () {

        const file = this.files[0];

        if (file) {

            const reader = new FileReader();

            reader.onload = function (e) {

                document.getElementById("profilePreview").src = e.target.result;

            };

            reader.readAsDataURL(file);

        }

    });

}

/* ---------- Email Validation ---------- */

const email = document.getElementById("email");

if (email) {

    email.addEventListener("keyup", function () {

        const pattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

        const message = document.getElementById("emailValidation");

        if (pattern.test(email.value)) {

            message.innerHTML = "✅ Valid Email Address";
            message.className = "match-success fw-bold mt-2 d-block";

        } else {

            message.innerHTML = "❌ Invalid Email Address";
            message.className = "match-error fw-bold mt-2 d-block";

        }

    });

}

/* ---------- Mobile Validation ---------- */

const mobile = document.getElementById("mobile");

if (mobile) {

    mobile.addEventListener("keyup", function () {

        this.value = this.value.replace(/\D/g, "");

        const message = document.getElementById("mobileValidation");

        if (/^[6-9]\d{9}$/.test(this.value)) {

            message.innerHTML = "✅ Valid Mobile Number";
            message.className = "match-success fw-bold mt-2 d-block";

        } else {

            message.innerHTML = "❌ Enter a valid 10-digit mobile number";
            message.className = "match-error fw-bold mt-2 d-block";

        }

    });

}

/* ---------- DOB Validation ---------- */

const dob = document.getElementById("dob");

if (dob) {

    dob.addEventListener("change", function () {

        const birthDate = new Date(this.value);
        const today = new Date();

        let age = today.getFullYear() - birthDate.getFullYear();

        const month = today.getMonth() - birthDate.getMonth();

        if (month < 0 || (month === 0 && today.getDate() < birthDate.getDate())) {

            age--;

        }

        const message = document.getElementById("dobValidation");

        if (age >= 18) {

            message.innerHTML = "✅ Age Verified (" + age + " years)";
            message.className = "match-success fw-bold mt-2 d-block";

        } else {

            message.innerHTML = "❌ You must be at least 18 years old";
            message.className = "match-error fw-bold mt-2 d-block";

        }

    });

}