GetProducts();
function GetProducts() {
    $.ajax({
        url: '/GetProductsForRetailer',
        method: 'GET',
        success: function (r) {
            let data = [];
            for (let i = 0; i < r.length; i++) {
                data.push([
                    i + 1,
                    `${r[i].statusId === 3 ? `<button id="${r[i].productId}" class='btnSellToConsumer btn btn-primary waves-effect waves-light' data-toggle="modal"  data-target=".bs-example-modal-lg">Sell To Consumer</button>` : ''}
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

let productId;
$(document).on("click", ".btnSellToConsumer", function () {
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
    if (confirm("Do you want to sell this product?")) {
        let consumer = $("#ddlConsumer").val();
        if (consumer && productId) {
            $.ajax({
                url: '/SellToConsumer',
                type: 'POST',
                data: { consumer, productId },
                success: function (res) {
                    if (res) {
                        alert(res)
                    }
                    else {
                        alert('Product Sold Successfully');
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


