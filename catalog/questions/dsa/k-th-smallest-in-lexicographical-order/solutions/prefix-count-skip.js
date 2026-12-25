/**
 * @param {number} n
 * @param {number} k
 * @return {number}
 */
function findKthNumber(n, k) {
    let cur = 1;
    let moves = k - 1;  // the number 1 is already the first in order
    while (moves > 0) {
        // Count the numbers from 1 to n that start with cur, one capped range per digit length.
        let steps = 0, low = cur, high = cur;
        while (low <= n) {
            const last = Math.min(high, n);
            const size = last - low + 1;
            steps += size;
            low *= 10;
            high = high * 10 + 9;
        }
        if (steps <= moves) {
            cur++;  // skip the whole block of numbers that start with cur
            moves -= steps;
        } else {
            cur *= 10;  // the answer starts with cur, so go one digit deeper
            moves--;
        }
    }
    return cur;
}
