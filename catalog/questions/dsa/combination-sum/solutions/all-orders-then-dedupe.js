/**
 * @param {number[]} candidates
 * @param {number} target
 * @return {number[][]}
 */
function combinationSum(candidates, target) {
    // Two arrays with the same numbers are different objects, so each combination is kept under its text.
    const found = new Map();

    function walk(remaining, path) {
        if (remaining === 0) {
            // Every order of one combination sorts the same way, so the map keeps it once.
            const combo = [...path].sort((a, b) => a - b);
            found.set(combo.join(","), combo);
            return;
        }
        for (const c of candidates) {
            if (c <= remaining) {
                path.push(c);
                walk(remaining - c, path);
                path.pop();
            }
        }
    }

    walk(target, []);
    return [...found.values()];
}
