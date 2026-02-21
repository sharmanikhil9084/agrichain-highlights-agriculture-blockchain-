GetProducts();
function GetProducts() {
    $.ajax({
        url: '/GetProductsForFarmer',
        method: 'GET',
        success: function (r) {
            let data = [];
            for (let i = 0; i < r.length; i++) {
                data.push([
                    i + 1,
                    `${r[i].statusId === 1 ? `<button id="${r[i].productId}" class='btnSendToDistributor btn btn-primary waves-effect waves-light' data-toggle="modal"  data-target=".bs-example-modal-lg">Send To Distributor</button>` : ''}
                    <button id="${r[i].productId}" class='btnViewHistory btn btn-primary waves-effect waves-light' data-toggle="modal"  data-target=".bs-example-modal-lg-view-history">View History</button>
                    `,
                    r[i].productName,
                    r[i].status,
                    r[i].categoryName,
                    r[i].description,
                    r[i].harvestDate,
                    r[i].createdAt,

                ]);
            }

            let table = new DataTable('#example', {
                data: data,
                columns: [
                    { title: "S.No", className: "text-center" },
                    { title: "Action", className: "text-center" },
                    { title: "Product Name", className: "text-center" },
                    { title: "Status", className: "text-center" },
                    { title: "Category Name", className: "text-center" },
                    { title: "Description", className: "text-center" },
                    { title: "Harvest Date", className: "text-center" },
                    { title: "Created At", className: "text-center" },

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
let productId;
$(document).on("click", ".btnSendToDistributor", function () {
    productId = $(this).attr("Id");
});
$(document).on("click", ".btnViewHistory", function () {
    productId = $(this).attr("Id");
    if (productId) {
        $.ajax({
            type: "POST",
            url: "GetProductHistory",
            data: { productId },
            success: function (res) {
                $("#div_product_history").html(res);
            }
        });
    }
});
$(".required").change(function () {
    if ($(this).val() == "") {
        $(this).css("border", "1px solid red");
    } else {
        $(this).css("border", "");
    }
});

$("#btnSubmit").click(function () {
    if (!validateInput()) {
        if (confirm("Do you want to add this product?")) {

            let productName = $("#txtProductName").val();
            let productCategory = $("#ddlProductCategory").val();
            let productDesc = $("#txtProductDescription").val();
            let distributorId = $("#ddlDistributor").val();
            let harvestingDate = $("#txtHarvestingDate").val();

            let formData = new FormData();
            formData.append("productName", productName);
            formData.append("productCategory", productCategory);
            formData.append("productDesc", productDesc);
            formData.append("distributorId", distributorId);
            formData.append("harvestingDate", harvestingDate);

            $(this).text("Please wait...").prop("disabled", true);
            $.ajax({
                url: '/AddProductDetails',
                type: 'POST',
                data: formData,
                contentType: false,
                processData: false,
                success: function (res) {
                    if (res) {
                        alert(res)
                    }
                    else {
                        alert('Product Added Successfully');
                        window.location.reload(true);
                    }
                },
                error: function (error) {
                    console.error("Error submitting data:", error);
                },
                complete: function () {
                    $("#btnSubmit").text("Submit").prop("disabled", false);
                },
            });
        }
    }
});

$("#btnSend").click(function () {
    if (confirm("Do you want to send this product to Distributor?")) {
        let distributorId = $("#ddlDistributor").val();
        if (distributorId && productId) {
            $.ajax({
                url: '/SendProductToDistributor',
                type: 'POST',
                data: { distributorId, productId },
                success: function (res) {
                    if (res) {
                        alert(res)
                    }
                    else {
                        alert('Product Sent To Distributor Successfully');
                        window.location.reload(true);
                    }
                },
                error: function (error) {
                    console.error("Error submitting data:", error);
                },
                complete: function () {
                    $("#btnSubmit").text("Submit").prop("disabled", false);
                },
            });
        }
        else {
            alert('Distributor not found');
        }
    }
});


