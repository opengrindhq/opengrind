/**
 * @param {number} n
 * @return {number}
 */
function findNthDigit(n) {
    // Numbers with d digits: 9 * 10^(d - 1) of them, and each adds d digits to the stream.
    let digits = 1, count = 9, start = 1;
    let m = n;
    while (m > digits * count) {
        m -= digits * count;
        digits++;
        count *= 10;
        start *= 10;
    }
    const number = start + Math.floor((m - 1) / digits);
    return Number(String(number)[(m - 1) % digits]);
}
