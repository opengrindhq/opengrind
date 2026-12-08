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
        marks[left]++;
        marks[right + 1]--;
    }
    const freq = new Array(m + 2).fill(0);
    let coins = 0;
    for (let i = 0; i < n; i++) {
        coins += marks[i];
        freq[coins]++;
    }
    const atLeast = new Array(m + 2).fill(0);
    for (let x = m; x >= 0; x--) {
        atLeast[x] = atLeast[x + 1] + freq[x];
    }
    return queries.map(x => (x <= m ? atLeast[x] : 0));
}
