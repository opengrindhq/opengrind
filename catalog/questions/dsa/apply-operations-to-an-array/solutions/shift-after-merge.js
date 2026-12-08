/**
 * @param {number[]} nums
 * @return {number[]}
 */
function applyOperations(nums) {
    const values = [...nums];
    const n = values.length;
    for (let i = 0; i + 1 < n; i++) {
        if (values[i] === values[i + 1]) {
            values[i] *= 2;
            values[i + 1] = 0;
        }
    }
    const kept = values.filter(v => v !== 0);
    while (kept.length < n) kept.push(0);
    return kept;
}
