/**
 * @param {string} s
 * @param {number[][]} queries
 * @return {number[]}
 */
function platesBetweenCandles(s, queries) {
    const answers = [];
    for (const [l, r] of queries) {
        let seenCandle = false;
        let pending = 0;
        let total = 0;
        // Walk the part of the row, collecting plates after the first candle; a candle closes them.
        for (let i = l; i <= r; i++) {
            if (s[i] === '|') {
                total += pending;
                pending = 0;
                seenCandle = true;
            } else if (seenCandle) {
                pending++;
            }
        }
        answers.push(total);
    }
    return answers;
}
