function validateInput() {
    let hasErrors = false;
    $(".required").each(function () {
        if ($(this).val() == "") {
            $(this).css("border", "1px solid red");
            hasErrors = true;
        } else {
            $(this).css("border", "");
        }
    });
    return hasErrors;
}

$(".required").change(function () {
    if ($(this).val() == "") {
        $(this).css("border", "1px solid red");
    } else {
        $(this).css("border", "");
    }
});

$("#btnUpdateDetails").click(function () {
    if (!validateInput()) {

        if (confirm("Do you want to update profile details?")) {
            let password = $("#txtPassword").val();
            let mobile = $("#txtMobile").val();

            $(this).text("Please wait...").prop("disabled", true);
            $.ajax({
                type: "POST",
                url: "/UpdateProfileDetails",
                data: { password: password, mobile: mobile },
                success: function (res) {
                    if (res) {
                        alert(res)
                        window.location.href = "/logout";
                    }
                },
                complete: function () {
                    $("#Update Details").text("Login").prop("disabled", false);
                },
            });
        }
    }
});