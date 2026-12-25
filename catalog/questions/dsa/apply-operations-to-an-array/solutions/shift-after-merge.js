/**
 * @param {number[]} nums
 * @return {number[]}
 */
function applyOperations(nums) {
    const values = [...nums];
    const n = values.length;
    for (let i = 0; i < n - 1; i++) {
        const first = values[i], second = values[i + 1];
        if (first === second) {
            values[i] *= 2;
            values[i + 1] = 0;
        }
    }
    const kept = [];
    for (const v of values) {
        if (v !== 0) kept.push(v);
    }
    while (kept.length < n) kept.push(0);
    return kept;
}
