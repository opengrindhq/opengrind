/**
 * @param {number[]} nums
 * @return {boolean}
 */
function circularArrayLoop(nums) {
    const n = nums.length;
    for (let start = 0; start < n; start++) {
        const forward = nums[start] > 0;
        let nxt = start;
        for (let step = 1; step <= n; step++) {
            const cur = nxt;
            if ((nums[cur] > 0) !== forward) break;
            nxt = (((cur + nums[cur]) % n) + n) % n;
            if (nxt === cur) break;
            if (nxt === start) return true;
        }
    }
    return false;
}
