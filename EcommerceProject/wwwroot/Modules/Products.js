$(document).ready(function () {
    $('#tableProduct').DataTable({
        "autoWidth": false,
        "responsive": true
    });
});


function Hidden(id) {
    Swal.fire({
        title: "Are You Sure",
        text: "You can't undo this!",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: "Yes, Hide it!"
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                url: `/Admin/Product/HiddenProduct?id=${id}`,
                type: 'POST',
                success: function (response) {
                    Swal.fire(
                        'Hide!',
                        'Your Product has been hidded.',
                        'success'
                    ).then(() => {
                        location.reload(); // Reload table after delete
                    });
                },
                error: function () {
                    Swal.fire(
                        'Error!',
                        'There was a problem hidding the category.',
                        'error'
                    );
                }
            });
        }
    });
}

function Activate(id) {
    Swal.fire({
        title: "Are You Sure",
        text: "You can't undo this!",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: "Yes, Active it!"
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                url: `/Admin/Product/ShowProduct?id=${id}`,
                type: 'POST',
                success: function (response) {
                    Swal.fire(
                        'Active?',
                        'Your Product has been Active.',
                        'success'
                    ).then(() => {
                        location.reload(); // Reload table after delete
                    });
                },
                error: function () {
                    Swal.fire(
                        'Error!',
                        'There was a problem activiting the product.',
                        'error'
                    );
                }
            });
        }
    });
}



function openCity(evt, cityName) {
    // Declare all variables
    var i, tabcontent, tablinks;

    // Get all elements with class="tabcontent" and hide them
    tabcontent = document.getElementsByClassName("tabcontent");
    for (i = 0; i < tabcontent.length; i++) {
        tabcontent[i].style.display = "none";
    }

    // Get all elements with class="tablinks" and remove the class "active"
    tablinks = document.getElementsByClassName("tablinks");
    for (i = 0; i < tablinks.length; i++) {
        tablinks[i].className = tablinks[i].className.replace(" active", "");
    }

    // Show the current tab, and add an "active" class to the button that opened the tab
    document.getElementById(cityName).style.display = "block";
    evt.currentTarget.className += " active";
}
document.getElementById("defaultOpen").click();


