$(document).ready(function () {
    GetUsers();
    function GetUsers() {
        $.ajax({
            url: '/GetUsers',
            method: 'GET',
            success: function (r) {
                let data = [];
                for (let i = 0; i < r.length; i++) {
                    data.push([
                        i + 1,
                        r[i].loginId,
                        r[i].mobile, r[i].roleName, r[i].status, r[i].createdDate,
                       `
                        <button id="${r[i].userId}" class='btnResetPassword'> Reset Password</button>
                       <button id="${r[i].userId}" class='btnEnableDisable'> ${r[i].status ? 'InActive' : 'Active'}</button>
                        `
                    ]);
                }
                let table = new DataTable('#example', {
                    data: data,
                    columns: [
                        { title: "S.No", className: "text-center" },
                        { title: "LoginId", className: "text-center" },
                        { title: "Mobile", className: "text-center" },
                        { title: "Role", className: "text-center" },
                        { title: "Status", className: "text-center" },
                        { title: "Created Date", className: "text-center" },
                        { title: "Action", className: "text-center" }
                    ],
                    paging: false,
                    scrollY: "300px",
                    scrollCollapse: false,
                    autoWidth: false,
                    dom: 'Bfrtip',
                    buttons: ['copyHtml5', 'excelHtml5', 'csvHtml5', 'pdfHtml5', 'print']
                });
            },
            error: function () {
                alert('Error loading data');
            }
        });
    }
    $(document).on("click", ".btnResetPassword", function () {
        if (confirm('Do you really want to reset?') == true) {
            let userId = $(this).attr("id");
            $.ajax({
                type: "POST",
                url: "/ResetPassword",
                data: { userId },
                success: function (res) {
                    if (res) {
                        alert(res)
                    }
                },

            });
        }
    });
    $(document).on("click", ".btnEnableDisable", function () {
        if (confirm('Do you really want to change status?') == true) {
            let userId = $(this).attr("id");
            $.ajax({
                type: "POST",
                url: "/EnableDisableUser",
                data: { userId },
                success: function (res) {
                    if (res) {
                        alert(res)
                        window.location.href = '/users';
                    }
                },

            });
        }
    });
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

    $("#btnSubmit").click(function () {
        if (!validateInput()) {
            if (confirm("Do you want to add user?")) {
                let loginId = $("#txtLoginId").val();
                let name = $("#txtName").val();
                let role = $("#ddlRole").val();
                let password = $("#txtPassword").val();
                let mobile = $("#txtMobile").val();
                $.ajax({
                    type: "POST",
                    url: "/AddUser",
                    data: { loginId, password, mobile, name, role },
                    beforeSend: function () {
                        $("#submitButton").text("Please wait...").prop("disabled", true);
                    },
                    complete: function () {
                        $("#submitButton").text("Submit").prop("disabled", false);
                    },
                    success: function (res) {
                        if (res) {
                            alert(res)
                        }
                        else {
                            alert('User Added Successfully');
                            window.location.reload(true);
                        }
                    },

                });
            }
        }
    });

});