/**
 * @param {string} s
 * @param {number[][]} queries
 * @return {number[]}
 */
function platesBetweenCandles(s, queries) {
    const n = s.length;
    // platesBefore[i] counts the plates in s[0..i-1].
    const platesBefore = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) {
        platesBefore[i + 1] = platesBefore[i] + (s[i] === '*' ? 1 : 0);
    }
    // nextCandle[i] is the first candle at or after i, or n if there is none.
    const nextCandle = new Array(n + 1).fill(n);
    for (let i = n - 1; i >= 0; i--) {
        nextCandle[i] = s[i] === '|' ? i : nextCandle[i + 1];
    }
    // prevCandle[i] is the last candle at or before i, or -1 if there is none.
    const prevCandle = new Array(n).fill(-1);
    let last = -1;
    for (let i = 0; i < n; i++) {
        if (s[i] === '|') last = i;
        prevCandle[i] = last;
    }
    return queries.map(([l, r]) => {
        const a = nextCandle[l];
        const b = prevCandle[r];
        return a < b ? platesBefore[b] - platesBefore[a + 1] : 0;
    });
}
