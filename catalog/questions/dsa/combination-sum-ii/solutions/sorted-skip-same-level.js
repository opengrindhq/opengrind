/**
 * @param {number[]} candidates
 * @param {number} target
 * @return {number[][]}
 */
function combinationSum2(candidates, target) {
    candidates = [...candidates].sort((a, b) => a - b);
    const result = [];
    const chosen = [];
    const walk = (start, remaining) => {
        if (remaining === 0) {
            result.push([...chosen]);
            return;
        }
        for (let i = start; i < candidates.length; i++) {
            if (i > start && candidates[i] === candidates[i - 1]) {
                continue;
            }
            if (candidates[i] > remaining) {
                break;
            }
            chosen.push(candidates[i]);
            walk(i + 1, remaining - candidates[i]);
            chosen.pop();
        }
    };
    walk(0, target);
    return result;
}
