/**
 * @param {number[]} nums
 * @return {boolean}
 */
function canJump(nums) {
    const last = nums.length - 1;
    const seen = new Array(nums.length).fill(false);
    seen[0] = true;
    const toVisit = [0];
    while (toVisit.length > 0) {
        const i = toVisit.pop();
        if (i === last) {
            return true;
        }
        for (let step = 1; step <= nums[i]; step++) {
            const j = i + step;
            if (j > last) {
                break;
            }
            if (!seen[j]) {
                seen[j] = true;
                toVisit.push(j);
            }
        }
    }
    return false;
}
