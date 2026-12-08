/**
 * @param {number[]} candidates
 * @param {number} target
 * @return {number[][]}
 */
function combinationSum2(candidates, target) {
    const sorted = [...candidates].sort((a, b) => a - b);
    const result = [];
    const chosen = [];
    const walk = (start, remaining) => {
        if (remaining === 0) {
            result.push([...chosen]);
            return;
        }
        for (let i = start; i < sorted.length; i++) {
            if (i > start && sorted[i] === sorted[i - 1]) {
                continue;
            }
            if (sorted[i] > remaining) {
                break;
            }
            chosen.push(sorted[i]);
            walk(i + 1, remaining - sorted[i]);
            chosen.pop();
        }
    };
    walk(0, target);
    return result;
}
