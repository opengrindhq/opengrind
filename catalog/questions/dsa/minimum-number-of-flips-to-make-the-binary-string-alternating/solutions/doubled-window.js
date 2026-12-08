/**
 * @param {string} s
 * @return {number}
 */
function minFlips(s) {
    const n = s.length;
    // Positions use the parity of the index in the doubled string, so the window is compared
    // with both alternating strings at once: the count and n minus the count.
    let count = 0;
    let best = n;
    for (let k = 0; k < 2 * n; k++) {
        if (s[k % n] !== String(k % 2)) count++;
        if (k >= n && s[k - n] !== String((k - n) % 2)) count--;
        if (k >= n - 1) best = Math.min(best, count, n - count);
    }
    return best;
}
