/**
 * @param {number} n
 * @param {number} k
 * @return {number}
 */
function findKthNumber(n, k) {
    // Step through the dictionary order one number at a time, k - 1 times.
    let cur = 1;
    for (let move = 1; move < k; move++) {
        const child = cur * 10;
        if (child <= n) {
            cur = child;  // the first longer number that starts with cur
        } else {
            if (cur >= n) cur = Math.floor(cur / 10);  // n itself has no next neighbour, so drop its last digit
            cur++;
            while (cur % 10 === 0) cur = Math.floor(cur / 10);  // adding one carried, so drop the zeros it made
        }
    }
    return cur;
}
