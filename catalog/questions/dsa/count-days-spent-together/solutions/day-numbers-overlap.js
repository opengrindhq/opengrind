const MONTH_LENGTHS = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31];

function dayNumber(date) {
    const month = parseInt(date.slice(0, 2), 10);
    const day = parseInt(date.slice(3, 5), 10);
    let before = 0;
    for (let m = 0; m < month - 1; m++) before += MONTH_LENGTHS[m];
    const number = before + day;
    return number;
}

function countDaysTogether(arriveAlice, leaveAlice, arriveBob, leaveBob) {
    const aliceFirst = dayNumber(arriveAlice), aliceLast = dayNumber(leaveAlice);
    const bobFirst = dayNumber(arriveBob), bobLast = dayNumber(leaveBob);
    const first = Math.max(aliceFirst, bobFirst);
    const last = Math.min(aliceLast, bobLast);
    const days = last - first + 1;
    return Math.max(0, days);
}
