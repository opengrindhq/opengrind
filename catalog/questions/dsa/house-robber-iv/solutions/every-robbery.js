/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function minCapability(nums, k) {
    const n = nums.length;
    let best = -1;
    for (let mask = 1; mask < 2 ** n; mask++) {
        // Bit i of mask says whether house i is robbed.
        const picked = [];
        let touching = false;
        let capability = 0;
        for (let i = 0; i < n; i++) {
            if ((mask >> i) & 1) {
                if (picked.length > 0 && picked[picked.length - 1] === i - 1) {
                    touching = true;
                }
                picked.push(i);
                capability = Math.max(capability, nums[i]);
            }
        }
        if (picked.length < k || touching) {
            continue;
        }
        if (best === -1 || capability < best) {
            best = capability;
        }
    }
    return best;
}
