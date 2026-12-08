const MONTH_DAYS = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31];

function isLeap(year) {
    return year % 4 === 0 && (year % 100 !== 0 || year % 400 === 0);
}

function dayNumber(date) {
    const [year, month, day] = date.split("-").map(Number);
    const earlier = year - 1;
    let total = 365 * earlier + Math.floor(earlier / 4) - Math.floor(earlier / 100) + Math.floor(earlier / 400);
    for (let m = 1; m < month; m++) {
        total += MONTH_DAYS[m - 1];
        if (m === 2 && isLeap(year)) total += 1;
    }
    return total + day;
}

function daysBetweenDates(date1, date2) {
    return Math.abs(dayNumber(date2) - dayNumber(date1));
}
