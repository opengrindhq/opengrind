function isLeap(year) {
    return year % 4 === 0 && (year % 100 !== 0 || year % 400 === 0);
}

function daysInMonth(year, month) {
    if (month === 2) return isLeap(year) ? 29 : 28;
    return [4, 6, 9, 11].includes(month) ? 30 : 31;
}

function dateText(year, month, day) {
    return [year, String(month).padStart(2, "0"), String(day).padStart(2, "0")].join("-");
}

function daysBetweenDates(date1, date2) {
    // Zero-padded dates in this form sort in calendar order.
    const [start, end] = [date1, date2].sort();
    let [year, month, day] = start.split("-").map(Number);
    let today = start;
    let steps = 0;
    while (today !== end) {
        day += 1;
        if (day > daysInMonth(year, month)) {
            day = 1;
            month += 1;
            if (month > 12) {
                month = 1;
                year += 1;
            }
        }
        today = dateText(year, month, day);
        steps += 1;
    }
    return steps;
}
