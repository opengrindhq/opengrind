/**
 * @param {number} day
 * @param {number} month
 * @param {number} year
 * @return {string}
 */
function dayOfTheWeek(day, month, year) {
    const names = ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];
    const isLeap = (y) => y % 4 === 0 && (y % 100 !== 0 || y % 400 === 0);

    // 1 January 1971 was a Friday, which is index 5 in names.
    // newYear and nextFirst only follow the count along: the answer needs just the total.
    let inYears = 0;
    let newYear = names[(5 + inYears) % 7];
    for (let y = 1971; y < year; y++) {
        const yearLength = isLeap(y) ? 366 : 365;
        inYears += yearLength;
        newYear = names[(5 + inYears) % 7]; // 1 January of the next year
    }

    const monthDays = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31];
    let inMonths = 0;
    let nextFirst = newYear;
    for (let m = 1; m < month; m++) {
        let monthLength = monthDays[m - 1];
        if (m === 2 && isLeap(year)) {
            monthLength++;
        }
        inMonths += monthLength;
        nextFirst = names[(5 + inYears + inMonths) % 7]; // the 1st of the next month
    }

    const rest = day - 1;
    const total = inYears + inMonths + rest;
    return names[(5 + total) % 7];
}
