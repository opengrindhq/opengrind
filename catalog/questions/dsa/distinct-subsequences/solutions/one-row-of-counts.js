/**
 * @param {string} s
 * @param {string} t
 * @return {number}
 */
function numDistinct(s, t) {
    const m = t.length;
    const ways = new Array(m + 1).fill(0);
    ways[0] = 1;
    for (const c of s) {
        for (let j = m; j >= 1; j--) {
            if (c === t[j - 1]) ways[j] += ways[j - 1];
        }
    }
    return ways[m];
}
