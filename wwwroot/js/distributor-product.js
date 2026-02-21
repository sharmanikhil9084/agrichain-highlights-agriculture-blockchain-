GetProducts();
function GetProducts() {
    $.ajax({
        url: '/GetProductsForDistributors',
        method: 'GET',
        success: function (r) {
            let data = [];
            for (let i = 0; i < r.length; i++) {
                data.push([
                    i + 1,
                    `${r[i].statusId === 2 ? `<button id="${r[i].productId}" class='btnSendToRetailer btn btn-primary waves-effect waves-light' data-toggle="modal"  data-target=".bs-example-modal-lg">Send To Retailer</button>` : ''}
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
                scrollY: "600px",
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

let productId;
$(document).on("click", ".btnSendToRetailer", function () {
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
$("#btnSend").click(function () {

    if (confirm("Do you want to send this product to Retailer?")) {
        let retailer = $("#ddlRetailer").val();
        if (retailer && productId) {
            $.ajax({
                url: '/SendProductToRetailer',
                type: 'POST',
                data: { retailer, productId },
                success: function (res) {
                    if (res) {
                        alert(res)
                    }
                    else {
                        alert('Product Sent To Retailer Successfully');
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


