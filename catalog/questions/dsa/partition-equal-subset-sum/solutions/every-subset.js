/**
 * @param {number[]} nums
 * @return {boolean}
 */
function canPartition(nums) {
    let total = 0;
    for (const x of nums) total += x;
    if (total % 2 !== 0) return false;
    const half = total / 2;

    function pick(i, soFar) {
        if (soFar === half) return true;
        if (soFar > half || i === nums.length) return false;
        // Put this number in the group, then try leaving it out (adding 0).
        for (const added of [nums[i], 0]) {
            if (pick(i + 1, soFar + added)) return true;
        }
        return false;
    }

    return pick(0, 0);
}
