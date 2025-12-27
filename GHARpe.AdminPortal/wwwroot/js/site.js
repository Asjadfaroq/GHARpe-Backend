// Auto-scroll to bottom of log container
function scrollToBottom(elementId) {
    const element = document.getElementById(elementId);
    if (element) {
        // Use smooth scrolling for better UX
        element.scrollTo({
            top: element.scrollHeight,
            behavior: 'smooth'
        });
    }
}

// Global function for Blazor to call
window.scrollToBottom = scrollToBottom;

// Initialize AJAX-based DataTable
function initializeEnhancedDataTable(tableId) {
    try {
        // Wait for jQuery and DataTables to be available
        if (typeof $ === 'undefined' || typeof $.fn === 'undefined' || typeof $.fn.DataTable === 'undefined') {
            console.log('jQuery or DataTables not loaded yet, retrying in 100ms...');
            setTimeout(() => initializeEnhancedDataTable(tableId), 100);
            return;
        }
        
        console.log('Initializing AJAX DataTable for:', tableId);
        
        if ($.fn.DataTable.isDataTable('#' + tableId)) {
            $('#' + tableId).DataTable().destroy();
        }
        
        var dataTable = $('#' + tableId).DataTable({
            processing: true,
            serverSide: false, // We'll use client-side processing for now
            deferRender: true,
            order: [[0, 'desc']],
            pageLength: 25,
            lengthMenu: [[10, 25, 50, 100, -1], [10, 25, 50, 100, "All"]],
            dom: 'Bfrtip',
            buttons: [
                {
                    extend: 'copy',
                    text: '<i class="fas fa-copy"></i>',
                    titleAttr: 'Copy to clipboard',
                    className: 'dt-button'
                },
                {
                    extend: 'csv',
                    text: '<i class="fas fa-file-csv"></i>',
                    titleAttr: 'Export to CSV',
                    className: 'dt-button'
                },
                {
                    extend: 'excel',
                    text: '<i class="fas fa-file-excel"></i>',
                    titleAttr: 'Export to Excel',
                    className: 'dt-button'
                },
                {
                    extend: 'pdf',
                    text: '<i class="fas fa-file-pdf"></i>',
                    titleAttr: 'Export to PDF',
                    className: 'dt-button'
                },
                {
                    extend: 'print',
                    text: '<i class="fas fa-print"></i>',
                    titleAttr: 'Print table',
                    className: 'dt-button'
                }
            ],
            language: {
                search: "",
                searchPlaceholder: "Search records...",
                lengthMenu: "Show _MENU_ entries",
                info: "Showing _START_ to _END_ of _TOTAL_ entries",
                infoEmpty: "Showing 0 to 0 of 0 entries",
                infoFiltered: "(filtered from _MAX_ total entries)",
                processing: "Loading...",
                paginate: {
                    first: "First",
                    last: "Last",
                    next: "Next",
                    previous: "Previous"
                }
            }
        });
        
        console.log('AJAX DataTable initialized successfully for:', tableId);
        return dataTable;
        
    } catch (error) {
        console.error('Error initializing DataTable:', error);
    }
}

// Initialize DataTable (legacy function for backward compatibility)
function initializeDataTable(tableId) {
    // Wait for jQuery and DataTables to be available
    if (typeof $ === 'undefined' || typeof $.fn === 'undefined' || typeof $.fn.DataTable === 'undefined') {
        console.log('jQuery or DataTables not loaded yet, retrying in 100ms...');
        setTimeout(() => initializeDataTable(tableId), 100);
        return;
    }
    
    console.log('Initializing DataTable for:', tableId);
    
    if ($.fn.DataTable.isDataTable('#' + tableId)) {
        $('#' + tableId).DataTable().destroy();
    }
    
    $('#' + tableId).DataTable({
        pageLength: 25,
        lengthMenu: [[10, 25, 50, 100, -1], [10, 25, 50, 100, "All"]],
        order: [[0, 'asc']],
        responsive: true,
        dom: 'Bfrtip',
        buttons: [
            'copy', 'csv', 'excel', 'pdf', 'print'
        ],
        language: {
            search: "Search:",
            lengthMenu: "Show _MENU_ entries per page",
            info: "Showing _START_ to _END_ of _TOTAL_ entries",
            infoEmpty: "Showing 0 to 0 of 0 entries",
            infoFiltered: "(filtered from _MAX_ total entries)",
            paginate: {
                first: "First",
                last: "Last",
                next: "Next",
                previous: "Previous"
            }
        }
    });
    
    console.log('DataTable initialized successfully for:', tableId);
}

// Print DataTable function
function printDataTable(tableId) {
    try {
        if (typeof $ === 'undefined' || typeof $.fn === 'undefined' || typeof $.fn.DataTable === 'undefined') {
            console.error('jQuery or DataTables not available');
            return;
        }
        
        var table = $('#' + tableId).DataTable();
        if (table) {
            console.log('Triggering print for table:', tableId);
            table.button('print').trigger();
        } else {
            console.error('DataTable not found for:', tableId);
        }
    } catch (error) {
        console.error('Error printing table:', error);
        // Fallback to browser print
        window.print();
    }
}

// Download CSV function
function downloadCsv(content, fileName) {
    console.log('Downloading CSV:', fileName);
    const blob = new Blob([content], { type: 'text/csv;charset=utf-8;' });
    const link = document.createElement('a');
    if (link.download !== undefined) {
        const url = URL.createObjectURL(blob);
        link.setAttribute('href', url);
        link.setAttribute('download', fileName);
        link.style.visibility = 'hidden';
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
        console.log('CSV download initiated');
    } else {
        console.error('Download not supported');
    }
}

// Download file from base64 data
function downloadFile(fileName, base64Data) {
    console.log('Downloading file:', fileName);
    const binaryString = atob(base64Data);
    const bytes = new Uint8Array(binaryString.length);
    for (let i = 0; i < binaryString.length; i++) {
        bytes[i] = binaryString.charCodeAt(i);
    }
    const blob = new Blob([bytes], { type: 'text/csv;charset=utf-8;' });
    const link = document.createElement('a');
    if (link.download !== undefined) {
        const url = URL.createObjectURL(blob);
        link.setAttribute('href', url);
        link.setAttribute('download', fileName);
        link.style.visibility = 'hidden';
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
        console.log('File download initiated');
    } else {
        console.error('Download not supported');
    }
}

// Debug function to check localStorage
function debugLocalStorage() {
    const token = localStorage.getItem('authToken');
    console.log('Debug localStorage:', {
        hasToken: !!token,
        tokenLength: token ? token.length : 0,
        tokenPreview: token ? token.substring(0, 20) + '...' : 'null'
    });
    return token;
}

// Click outside handler for dropdowns
function addClickOutsideHandler(elementId, dotNetHelper) {
    document.addEventListener('click', function(event) {
        const element = document.getElementById(elementId);
        if (element && !element.contains(event.target)) {
            dotNetHelper.invokeMethodAsync('OnClickOutside');
        }
    });
}

// Configure Toastr for better UX
function configureToastr() {
    if (typeof toastr !== 'undefined') {
        toastr.options = {
            closeButton: true,
            debug: false,
            newestOnTop: true,
            progressBar: true,
            positionClass: "toast-top-right",
            preventDuplicates: false,
            onclick: null,
            showDuration: "300",
            hideDuration: "1000",
            timeOut: "5000",
            extendedTimeOut: "1000",
            showEasing: "swing",
            hideEasing: "linear",
            showMethod: "fadeIn",
            hideMethod: "fadeOut"
        };
        console.log('Toastr configured successfully');
    } else {
        console.log('Toastr not loaded yet, retrying in 100ms...');
        setTimeout(configureToastr, 100);
    }
}

// Initialize Toastr configuration when DOM is ready
if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', configureToastr);
} else {
    configureToastr();
}

// Open URL in new tab
function openInNewTab(url) {
    window.open(url, '_blank', 'noopener,noreferrer');
}

// Global functions for Blazor to call
window.initializeDataTable = initializeDataTable;
window.initializeEnhancedDataTable = initializeEnhancedDataTable;
window.printDataTable = printDataTable;
window.downloadCsv = downloadCsv;
window.downloadFile = downloadFile;
window.debugLocalStorage = debugLocalStorage;
window.addClickOutsideHandler = addClickOutsideHandler;
window.openInNewTab = openInNewTab; 