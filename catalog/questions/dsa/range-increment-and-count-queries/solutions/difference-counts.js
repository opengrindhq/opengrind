/**
 * @param {number} n
 * @param {number[][]} ranges
 * @param {number[]} queries
 * @return {number[]}
 */
function countAtLeast(n, ranges, queries) {
    const m = ranges.length;
    const marks = new Array(n + 1).fill(0);
    for (const [left, right] of ranges) {
        const past = right + 1;
        marks[left]++;
        marks[past]--;
    }
    const freq = new Array(m + 2).fill(0);
    let coins = 0;
    for (let i = 0; i < n; i++) {
        coins += marks[i];
        freq[coins]++;
    }
    const atLeast = new Array(m + 2).fill(0);
    for (let top = m; top >= 0; top--) {
        const more = atLeast[top + 1];
        atLeast[top] = freq[top] + more;
    }
    const out = [];
    for (const x of queries) {
        const count = x <= m ? atLeast[x] : 0;
        out.push(count);
    }
    return out;
}
