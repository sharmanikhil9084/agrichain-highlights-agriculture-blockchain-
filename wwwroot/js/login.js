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

$("#btnLogin").click(function () {
    if (!validateInput()) {
        let userId = $("#txtUserId").val();
        let password = $("#txtPassword").val();
        let roleId = $("#ddlRoleId").val();

        $(this).text("Please wait...").prop("disabled", true);
        $.ajax({
            type: "POST",
            url: "/CheckUserLogin",
            data: { userId, password, roleId },
            success: function (res) {
                var arr = res.split(',');
                if (arr[0] == "false") {
                    $("#loginError").text(arr[1]).css({
                        "color": "red"
                    });
                }
                else if (arr[0] == "true") {
                    if (arr[1] == "Admin") {
                        window.location.href = "/users";
                    }
                    else if (arr[1] == "Consumer") {
                        window.location.href = "/consumer-product";

                    }
                    else if (arr[1] == "Distributor") {
                        window.location.href = "/distributor-product";

                    }
                    else if (arr[1] == "Farmer") {
                        window.location.href = "/add-product";

                    }
                    else if (arr[1] == "Retailer") {
                        window.location.href = "/retailer-product";
                    }
                }
                else {
                    $("#loginError").text(res).css({
                        "color": "red"
                    });
                }
            },
            complete: function () {
                $("#btnLogin").text("Login").prop("disabled", false);
            },
        });
    }
});