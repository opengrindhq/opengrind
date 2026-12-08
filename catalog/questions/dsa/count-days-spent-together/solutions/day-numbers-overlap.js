const MONTH_LENGTHS = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31];

function dayNumber(date) {
    const month = parseInt(date.slice(0, 2), 10);
    const day = parseInt(date.slice(3, 5), 10);
    let total = day;
    for (let m = 0; m < month - 1; m++) total += MONTH_LENGTHS[m];
    return total;
}

function countDaysTogether(arriveAlice, leaveAlice, arriveBob, leaveBob) {
    const first = Math.max(dayNumber(arriveAlice), dayNumber(arriveBob));
    const last = Math.min(dayNumber(leaveAlice), dayNumber(leaveBob));
    return Math.max(0, last - first + 1);
}
