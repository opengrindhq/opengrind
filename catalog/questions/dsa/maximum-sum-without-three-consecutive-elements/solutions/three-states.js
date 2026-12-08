/**
 * @param {number[]} nums
 * @return {number}
 */
function maxSumNoThree(nums) {
    let skip = 0, one = -Infinity, two = -Infinity;
    for (const x of nums) {
        const nskip = Math.max(skip, one, two);
        const none = skip + x;
        const ntwo = one + x;
        skip = nskip;
        one = none;
        two = ntwo;
    }
    return Math.max(skip, one, two);
}
