const MONTH_DAYS = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31];

function isLeap(year) {
    return year % 4 === 0 && (year % 100 !== 0 || year % 400 === 0);
}

function dayNumber(date) {
    const [year, month, day] = date.split("-").map(Number);
    const earlier = year - 1;
    const leapDays = Math.floor(earlier / 4) - Math.floor(earlier / 100) + Math.floor(earlier / 400);
    const inYears = 365 * earlier + leapDays;
    let inMonths = 0;
    for (let m = 1; m < month; m++) {
        const leapDay = m === 2 && isLeap(year) ? 1 : 0;
        const monthLength = MONTH_DAYS[m - 1] + leapDay;
        inMonths += monthLength;
    }
    const number = inYears + inMonths + day;
    return number;
}

function daysBetweenDates(date1, date2) {
    const first = dayNumber(date1);
    const second = dayNumber(date2);
    const gap = Math.abs(second - first);
    return gap;
}
