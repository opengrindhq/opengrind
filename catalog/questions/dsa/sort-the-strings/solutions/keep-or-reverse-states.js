/**
 * @param {string[]} words
 * @param {number[]} costs
 * @return {number}
 */
function minReverseCost(words, costs) {
    const n = words.length;
    const flipped = words.map(w => w.split('').reverse().join(''));
    let best = [0, costs[0]];
    for (let i = 1; i < n; i++) {
        const forms = [words[i], flipped[i]];
        const add = [0, costs[i]];
        const current = [Infinity, Infinity];
        for (let s = 0; s < 2; s++) {
            for (let t = 0; t < 2; t++) {
                if (best[t] === Infinity) continue;
                const prev = t === 0 ? words[i - 1] : flipped[i - 1];
                if (prev <= forms[s]) current[s] = Math.min(current[s], best[t] + add[s]);
            }
        }
        best = current;
    }
    const result = Math.min(best[0], best[1]);
    return result === Infinity ? -1 : result;
}
