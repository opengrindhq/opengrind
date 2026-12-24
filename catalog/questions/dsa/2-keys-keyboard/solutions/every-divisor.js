/**
 * @param {number} n
 * @return {number}
 */
function minSteps(n) {
    const best = new Array(n + 1).fill(0);  // best[i]: fewest steps to show i letters
    for (let i = 2; i <= n; i++) {
        let pastes = i - 1;  // from the single letter: copy once, then paste one letter at a time
        let cost = 1 + pastes;
        let fewest = cost;
        for (let d = 2; d < i; d++) {
            if (i % d === 0) {
                pastes = i / d - 1;  // from a screen of d letters
                cost = best[d] + 1 + pastes;
                fewest = Math.min(fewest, cost);
            }
        }
        best[i] = fewest;
    }
    return best[n];
}
