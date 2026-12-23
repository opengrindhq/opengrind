/**
 * @param {number[]} nums
 * @return {number[]}
 */
function singleNumber(nums) {
    let total = 0;
    for (const value of nums) {
        total ^= value; // a pair cancels itself out
    }
    const low = total & -total; // the lowest place where the two singles differ
    let first = 0;
    for (const value of nums) {
        if ((value & low) !== 0) {
            first ^= value; // only the group that has the bit
        }
    }
    const second = total ^ first;
    return [first, second];
}
