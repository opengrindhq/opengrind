/**
 * @param {number} k
 * @return {number}
 */
function findMinFibonacciNumbers(k) {
    const fibs = [1, 2];
    while (fibs[fibs.length - 1] <= k) {
        fibs.push(fibs[fibs.length - 1] + fibs[fibs.length - 2]);
    }
    let count = 0;
    let i = fibs.length - 1;
    let rest = k;
    while (rest > 0) {
        // The list is in order, so the index only ever moves down while the leftover shrinks.
        while (fibs[i] > rest) i--;
        const taken = fibs[i];
        rest -= taken;
        count++;
    }
    return count;
}
