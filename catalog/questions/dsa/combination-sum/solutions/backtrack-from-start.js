/**
 * @param {number[]} candidates
 * @param {number} target
 * @return {number[][]}
 */
function combinationSum(candidates, target) {
    const ordered = [...candidates].sort((a, b) => a - b);
    const result = [];
    const path = [];

    function search(start, remaining) {
        if (remaining === 0) {
            result.push(path.slice());
            return;
        }
        for (let i = start; i < ordered.length; i++) {
            const c = ordered[i];
            if (c > remaining) {
                break;
            }
            path.push(c);
            // Pass i, not i + 1: the same candidate may be picked again, but earlier ones are never revisited.
            search(i, remaining - c);
            path.pop();
        }
    }

    search(0, target);
    return result;
}
