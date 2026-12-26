/**
 * @param {number[]} nums
 * @return {number}
 */
function maxSumNoThree(nums) {
    // The best sum for each run at the end: no run, a run of one, a run of two.
    let skip = 0, one = -Infinity, two = -Infinity;
    for (const x of nums) {
        const newSkip = Math.max(skip, one, two);
        const newOne = skip + x;
        const newTwo = one + x;
        skip = newSkip;
        one = newOne;
        two = newTwo;
    }
    return Math.max(skip, one, two);
}
