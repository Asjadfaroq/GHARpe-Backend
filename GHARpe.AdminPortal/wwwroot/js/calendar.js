// Calendar functionality for job scheduling
let calendar = null;
let myCalendar = null;

// Initialize admin calendar
window.initializeCalendar = function (events) {
    const calendarEl = document.getElementById('calendar');
    if (!calendarEl) return;

    // Destroy existing calendar if it exists
    if (calendar) {
        calendar.destroy();
    }

    // Ensure events is an array
    if (!events || !Array.isArray(events)) {
        console.warn('Calendar events is null or not an array:', events);
        events = [];
    }

    // Convert events to FullCalendar format
    const calendarEvents = events.map(event => ({
        id: event.id,
        title: event.title,
        start: event.start,
        end: event.end,
        backgroundColor: event.color,
        borderColor: event.color,
        textColor: '#ffffff',
        extendedProps: {
            status: event.status,
            jobType: event.jobType,
            priority: event.priority,
            location: event.location,
            assignedToUserName: event.assignedToUserName,
            assignedToUserId: event.assignedToUserId,
            tags: event.tags
        }
    }));

    calendar = new FullCalendar.Calendar(calendarEl, {
        initialView: 'dayGridMonth',
        headerToolbar: {
            left: 'prev,next today',
            center: 'title',
            right: 'dayGridMonth,timeGridWeek,timeGridDay'
        },
        events: calendarEvents,
        eventClick: function(info) {
            // Handle event click - show job details modal
            window.location.href = `/scheduling?jobId=${info.event.id}`;
        },
        eventDidMount: function(info) {
            // Add tooltip with job details
            const event = info.event;
            const props = event.extendedProps;
            
            let tooltipContent = `
                <strong>${event.title}</strong><br>
                <strong>Assigned to:</strong> ${props.assignedToUserName}<br>
                <strong>Status:</strong> ${props.status}<br>
                <strong>Priority:</strong> ${props.priority || 'Not set'}<br>
                <strong>Type:</strong> ${props.jobType || 'Not set'}<br>
                <strong>Location:</strong> ${props.location || 'Not specified'}<br>
                <strong>Time:</strong> ${event.start.toLocaleTimeString()} - ${event.end.toLocaleTimeString()}
            `;
            
            if (props.tags && props.tags.length > 0) {
                tooltipContent += `<br><strong>Tags:</strong> ${props.tags.join(', ')}`;
            }
            
            $(info.el).tooltip({
                title: tooltipContent,
                html: true,
                placement: 'top',
                trigger: 'hover'
            });
        },
        height: 'auto',
        editable: true,
        selectable: true,
        selectMirror: true,
        dayMaxEvents: true,
        weekends: true,
        select: function(arg) {
            // Handle date selection for creating new job
            const startDate = arg.startStr;
            const endDate = arg.endStr;
            window.location.href = `/scheduling?startDate=${startDate}&endDate=${endDate}`;
        },
        eventDrop: function(info) {
            // Handle event drag and drop for rescheduling
            const event = info.event;
            const newStart = event.start;
            const newEnd = event.end;
            
            // You can implement AJAX call here to update the job schedule
            console.log('Job rescheduled:', {
                id: event.id,
                newStart: newStart,
                newEnd: newEnd
            });
        }
    });

    calendar.render();
};

// Initialize worker calendar
window.initializeMyCalendar = function (events) {
    const calendarEl = document.getElementById('my-calendar');
    if (!calendarEl) return;

    // Destroy existing calendar if it exists
    if (myCalendar) {
        myCalendar.destroy();
    }

    // Ensure events is an array
    if (!events || !Array.isArray(events)) {
        console.warn('My calendar events is null or not an array:', events);
        events = [];
    }

    // Convert events to FullCalendar format
    const calendarEvents = events.map(event => ({
        id: event.id,
        title: event.title,
        start: event.start,
        end: event.end,
        backgroundColor: event.color,
        borderColor: event.color,
        textColor: '#ffffff',
        extendedProps: {
            status: event.status,
            jobType: event.jobType,
            priority: event.priority,
            location: event.location,
            tags: event.tags
        }
    }));

    myCalendar = new FullCalendar.Calendar(calendarEl, {
        initialView: 'dayGridMonth',
        headerToolbar: {
            left: 'prev,next today',
            center: 'title',
            right: 'dayGridMonth,timeGridWeek,timeGridDay'
        },
        events: calendarEvents,
        eventClick: function(info) {
            // Handle event click - show job details modal
            window.location.href = `/my-schedule?jobId=${info.event.id}`;
        },
        eventDidMount: function(info) {
            // Add tooltip with job details
            const event = info.event;
            const props = event.extendedProps;
            
            let tooltipContent = `
                <strong>${event.title}</strong><br>
                <strong>Status:</strong> ${props.status}<br>
                <strong>Priority:</strong> ${props.priority || 'Not set'}<br>
                <strong>Type:</strong> ${props.jobType || 'Not set'}<br>
                <strong>Location:</strong> ${props.location || 'Not specified'}<br>
                <strong>Time:</strong> ${event.start.toLocaleTimeString()} - ${event.end.toLocaleTimeString()}
            `;
            
            if (props.tags && props.tags.length > 0) {
                tooltipContent += `<br><strong>Tags:</strong> ${props.tags.join(', ')}`;
            }
            
            $(info.el).tooltip({
                title: tooltipContent,
                html: true,
                placement: 'top',
                trigger: 'hover'
            });
        },
        height: 'auto',
        editable: false, // Workers can't edit calendar
        selectable: false,
        dayMaxEvents: true,
        weekends: true
    });

    myCalendar.render();
};

// Utility function to format date for input fields
window.formatDateForInput = function(date) {
    const d = new Date(date);
    const year = d.getFullYear();
    const month = String(d.getMonth() + 1).padStart(2, '0');
    const day = String(d.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
};

// Utility function to format time for input fields
window.formatTimeForInput = function(date) {
    const d = new Date(date);
    const hours = String(d.getHours()).padStart(2, '0');
    const minutes = String(d.getMinutes()).padStart(2, '0');
    return `${hours}:${minutes}`;
};

// Utility function to format datetime for input fields
window.formatDateTimeForInput = function(date) {
    const d = new Date(date);
    const year = d.getFullYear();
    const month = String(d.getMonth() + 1).padStart(2, '0');
    const day = String(d.getDate()).padStart(2, '0');
    const hours = String(d.getHours()).padStart(2, '0');
    const minutes = String(d.getMinutes()).padStart(2, '0');
    return `${year}-${month}-${day}T${hours}:${minutes}`;
}; 