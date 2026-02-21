GetProducts();
function GetProducts() {
    $.ajax({
        url: '/GetProductsForConsumer',
        method: 'GET',
        success: function (r) {
            let data = [];
            for (let i = 0; i < r.length; i++) {
                data.push([
                    i + 1,
                    `<button id="${r[i].productId}" class='checkProduct btn btn-primary waves-effect waves-light' data-toggle="modal" data-target=".bs-example-modal-lg">Check Product Authenticity</button>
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
$(document).on("click", ".checkProduct", function () {
    productId = $(this).attr("Id");
    if (productId) {
        $.ajax({
            type: "POST",
            url: "/GetQrCodeDetails",
            data: { productId },
            success: function (response) {
                if (response !== "") {
                    $('#qr-code').empty();
                    var qrcode = new QRCode(document.getElementById("qr-code"), {
                        text: response,
                        width: 128,
                        height: 128,
                        colorDark: "#000000",
                        colorLight: "#ffffff",
                    });

                    $.ajax({
                        type: "POST",
                        url: "/GetProductCertificateDetails",
                        data: { productId },
                        success: function (response) {
                            if (response !== "") {
                                let qrImgSrc = $("#qr-code img").attr("src");
                                $("#printarea").html(response);
                                $(".qrcode").attr("src", qrImgSrc);
                                setTimeout(printFunc(), 1000)
                            }
                        },
                    });
                }
            },
        });
    }
});
function printFunc() {
    let divToPrint = document.getElementById('printarea');
    let htmlToPrint = divToPrint.innerHTML;
    let newWin = window.open('', 'Print-Window');
    newWin.document.write(htmlToPrint);
    newWin.print();
    newWin.close();
}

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
