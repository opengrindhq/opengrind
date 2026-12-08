'use strict';
// Days as the warehouse writes them: YYYY-MM-DD, such as 2027-03-09.
//
// Written with the zeros, two days sort as text in calendar order.

function daysInMonth(year, month) {
    if (month === 2) return year % 4 === 0 && (year % 100 !== 0 || year % 400 === 0) ? 29 : 28;
    return [4, 6, 9, 11].includes(month) ? 30 : 31;
}

/** Whether the text is a real day written YYYY-MM-DD. */
function isDay(text) {
    if (!/^[0-9]{4}-[0-9]{2}-[0-9]{2}$/.test(text)) return false;
    const year = Number(text.slice(0, 4));
    const month = Number(text.slice(5, 7));
    const day = Number(text.slice(8));
    return month >= 1 && month <= 12 && day >= 1 && day <= daysInMonth(year, month);
}

module.exports = { isDay, daysInMonth };
