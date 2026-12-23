/**
 * @param {number[]} nums
 * @return {number}
 */
function jump(nums) {
    let jumps = 0;
    let end = 0;    // last cell of the block reached with `jumps` jumps
    let reach = 0;  // furthest cell one more jump can get to, from the cells scanned so far
    for (let i = 0; i < nums.length - 1; i++) {
        const far = i + nums[i];  // where the longest jump from here lands
        reach = Math.max(reach, far);
        if (i === end) {
            jumps++;
            end = reach;
        }
    }
    return jumps;
}
