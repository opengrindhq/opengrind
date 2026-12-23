/**
 * @param {number[]} nums
 * @return {boolean}
 */
function canPartition(nums) {
    let total = 0;
    for (const x of nums) total += x;
    if (total % 2 !== 0) return false;
    const target = total / 2;
    const reach = new Array(target + 1).fill(false);
    reach[0] = true;
    for (const x of nums) {
        // Go down from the target so each number is used at most once.
        for (let s = target; s >= x; s--) {
            const rest = s - x;
            if (reach[rest]) reach[s] = true;
        }
    }
    return reach[target];
}
