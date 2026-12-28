/**
 * @param {number} n
 * @param {number[][]} ranges
 * @param {number[]} queries
 * @return {number[]}
 */
function countAtLeast(n, ranges, queries) {
    const coins = new Array(n).fill(0);
    for (const [left, right] of ranges) {
        for (let box = left; box <= right; box++) {
            coins[box]++;
        }
    }
    const out = [];
    for (const x of queries) {
        let count = 0;
        for (const held of coins) {
            if (held >= x) {
                count++;
            }
        }
        out.push(count);
    }
    return out;
}
