/**
 * @param {number[]} nums
 * @param {number} pivot
 * @return {number[]}
 */
function pivotArray(nums, pivot) {
    const smaller = [], equal = [], larger = [];
    for (const x of nums) {
        if (x < pivot) {
            smaller.push(x);
        } else if (x === pivot) {
            equal.push(x);
        } else {
            larger.push(x);
        }
    }
    const result = [...smaller, ...equal, ...larger];
    return result;
}
