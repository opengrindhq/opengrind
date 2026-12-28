/**
 * @param {string[]} words
 * @param {number[]} costs
 * @return {number}
 */
function minReverseCost(words, costs) {
    const n = words.length;
    const flipped = words.map(w => w.split('').reverse().join(''));
    let best = [0, costs[0]]; // cheapest totals: this word kept, this word reversed
    for (let i = 1; i < n; i++) {
        const before = [words[i - 1], flipped[i - 1]];
        const forms = [words[i], flipped[i]];
        const adds = [0, costs[i]];
        const current = [Infinity, Infinity];
        for (let s = 0; s < 2; s++) {
            const keptFits = before[0] <= forms[s];
            const reversedFits = before[1] <= forms[s];
            const start = Math.min(keptFits ? best[0] : Infinity, reversedFits ? best[1] : Infinity);
            const total = start + adds[s];
            current[s] = total;
        }
        best = current;
    }
    const result = Math.min(best[0], best[1]);
    return result === Infinity ? -1 : result;
}
