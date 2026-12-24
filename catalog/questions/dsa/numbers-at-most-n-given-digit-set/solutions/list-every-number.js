/**
 * @param {string[]} digits
 * @param {number} n
 * @return {number}
 */
function atMostNGivenDigitSet(digits, n) {
    // Build numbers one digit at a time. A number above n can't become a smaller one by adding digits, so drop it.
    let count = 0;
    let frontier = digits.slice();
    while (frontier.length > 0) {
        const tested = frontier;
        const passed = tested.filter((s) => Number(s) <= n);
        count += passed.length;
        frontier = [];
        for (const s of passed) {
            for (const d of digits) frontier.push(s + d);
        }
    }
    return count;
}
