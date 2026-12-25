/**
 * @param {number} n
 * @param {number} k
 * @return {number[]}
 */
function numsSameConsecDiff(n, k) {
    let level = [1, 2, 3, 4, 5, 6, 7, 8, 9];
    for (let len = 1; len < n; len++) {
        const grown = [];
        for (const value of level) {
            const last = value % 10;
            const up = last + k;
            const down = last - k;
            // A Set keeps k = 0 from adding the same digit twice.
            for (const digit of new Set([up, down])) {
                if (digit >= 0 && digit <= 9) grown.push(value * 10 + digit);
            }
        }
        level = grown;
    }
    return level;
}
