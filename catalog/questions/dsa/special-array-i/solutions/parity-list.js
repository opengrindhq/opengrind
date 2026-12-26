/**
 * @param {number[]} nums
 * @return {boolean}
 */
function isArraySpecial(nums) {
    const parities = nums.map((value) => value % 2);
    for (let i = 1; i < parities.length; i++) {
        const prevParity = parities[i - 1];
        const curParity = parities[i];
        const sameParity = prevParity === curParity;
        if (sameParity) return false;
    }
    return true;
}
