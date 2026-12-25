/**
 * @param {number[]} nums
 * @param {number} target
 * @return {number[]}
 */
function targetIndices(nums, target) {
    let below = 0, equal = 0;
    for (const v of nums) {
        if (v < target) {
            below++;
        } else if (v === target) {
            equal++;
        }
    }
    const positions = [];
    for (let i = 0; i < equal; i++) {
        positions.push(below + i);
    }
    return positions;
}
