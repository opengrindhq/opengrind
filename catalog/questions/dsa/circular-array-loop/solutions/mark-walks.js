/**
 * @param {number[]} nums
 * @return {boolean}
 */
function circularArrayLoop(nums) {
    const n = nums.length;
    // The start of the walk that reached each index first, or -1 if no walk has.
    const owner = new Array(n).fill(-1);
    for (let start = 0; start < n; start++) {
        if (owner[start] !== -1) continue;
        const forward = nums[start] > 0;
        let cur = start;
        while (true) {
            if (owner[cur] === start) return true;
            if (owner[cur] !== -1 || (nums[cur] > 0) !== forward) break;
            owner[cur] = start;
            const nxt = (((cur + nums[cur]) % n) + n) % n;
            if (nxt === cur) break;
            cur = nxt;
        }
    }
    return false;
}
