/**
 * @param {number[]} nums
 * @param {number} target
 * @return {number[]}
 */
function targetIndices(nums, target) {
    const ordered = [...nums].sort((a, b) => a - b);
    const positions = [];
    for (let i = 0; i < ordered.length; i++) {
        const v = ordered[i];
        if (v === target) {
            positions.push(i);
        }
    }
    return positions;
}
