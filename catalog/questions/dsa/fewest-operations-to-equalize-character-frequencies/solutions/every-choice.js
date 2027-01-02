/**
 * @param {string} s
 * @return {number}
 */
function makeStringGood(s) {
    const n = s.length;
    const counts = new Array(26).fill(0);
    for (let i = 0; i < n; i++) counts[s.charCodeAt(i) - 97]++;
    const present = [];
    for (let letter = 0; letter < 26; letter++) {
        if (counts[letter] > 0) present.push(letter);
    }
    const k = present.length;
    let best = n;
    for (let f = 1; f <= n; f++) {
        const costs = [];
        // Bit i of choice says whether the i-th present letter is kept at f or cleared.
        for (let choice = 1; choice < (1 << k); choice++) {
            let cost = 0;
            let passed = 0; // how many the last letter can pass on
            for (let i = 0; i < k; i++) {
                const count = counts[present[i]];
                if (i > 0 && present[i - 1] !== present[i] - 1) passed = 0; // not neighbours in the alphabet
                if ((choice >> i) & 1) {
                    const shortBy = Math.max(0, f - count);
                    const extra = Math.max(0, count - f);
                    cost += extra + shortBy - Math.min(passed, shortBy);
                    passed = extra;
                } else {
                    cost += count;
                    passed = count;
                }
            }
            costs.push(cost);
        }
        const cheapest = costs.reduce((a, b) => Math.min(a, b));
        best = Math.min(best, cheapest);
    }
    return best;
}
