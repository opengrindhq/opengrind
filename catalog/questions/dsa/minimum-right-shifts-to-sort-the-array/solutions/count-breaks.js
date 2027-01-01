/**
 * @param {number[]} nums
 * @return {number}
 */
function minimumRightShifts(nums) {
    const n = nums.length;
    let drops = 0;
    let at = n - 1;
    for (let i = 0; i < n; i++) {
        // After the last value comes the first one: the row is read as a ring.
        const j = (i + 1) % n;
        const value = nums[i];
        const after = nums[j];
        if (value > after) {
            drops++;
            at = i;
        }
    }
    if (drops > 1) {
        return -1;
    }
    // The values after the drop must all come round to the front, one for each shift.
    return n - 1 - at;
}
