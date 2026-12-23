/**
 * @param {number[]} candidates
 * @param {number} target
 * @return {number[][]}
 */
function combinationSum2(candidates, target) {
    candidates = [...candidates].sort((a, b) => a - b);
    // Two arrays with the same values are different objects, so each set is kept under its text.
    const found = new Map();
    const chosen = [];
    const walk = (start, remaining) => {
        if (remaining === 0) {
            found.set(chosen.join(","), [...chosen]);
            return;
        }
        for (let i = start; i < candidates.length; i++) {
            if (candidates[i] > remaining) {
                break;
            }
            chosen.push(candidates[i]);
            walk(i + 1, remaining - candidates[i]);
            chosen.pop();
        }
    };
    walk(0, target);
    return [...found.values()];
}
