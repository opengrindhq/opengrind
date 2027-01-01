/**
 * @param {number[]} nums
 * @return {number}
 */
function minimumRightShifts(nums) {
    const n = nums.length;
    for (let shifts = 0; shifts < n; shifts++) {
        // After this many right shifts, the value from position start is at the front.
        const start = (n - shifts) % n;
        const row = nums.slice(start).concat(nums.slice(0, start));
        let inOrder = true;
        for (let i = 0; i < n - 1; i++) {
            const value = row[i];
            const after = row[i + 1];
            if (value > after) {
                inOrder = false;
                break;
            }
        }
        if (inOrder) {
            return shifts;
        }
    }
    return -1;
}
