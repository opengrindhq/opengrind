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
    const tooMuch = 2 * n + 2; // above any real answer
    let best = tooMuch;
    for (let f = 1; f <= n; f++) {
        // Cheapest cost so far with the last letter cleared (none left) or kept at f.
        let clearCost = 0, keepCost = tooMuch;
        let prev = 0; // how many of the last letter s has
        for (let i = 0; i < k; i++) {
            const letter = present[i];
            const count = counts[letter];
            if (i > 0 && present[i - 1] !== letter - 1) {
                // An absent letter lies between: filling it never saves anything, and nothing is passed on over it.
                clearCost = Math.min(clearCost, keepCost);
                keepCost = tooMuch;
                prev = 0;
            }
            // Clearing costs one per occurrence, whether each is deleted or moved on.
            const newClear = Math.min(clearCost, keepCost) + count;
            const shortBy = Math.max(0, f - count);
            const extra = Math.max(0, count - f);
            // A cleared letter can pass on all it had, a kept one only what it had above f.
            const fromCleared = Math.min(prev, shortBy);
            const fromKept = Math.min(Math.max(0, prev - f), shortBy);
            const afterCleared = clearCost + extra + shortBy - fromCleared;
            const afterKept = keepCost + extra + shortBy - fromKept;
            const newKeep = Math.min(afterCleared, afterKept);
            clearCost = newClear;
            keepCost = newKeep;
            prev = count;
        }
        const total = Math.min(clearCost, keepCost);
        best = Math.min(best, total);
    }
    return best;
}
