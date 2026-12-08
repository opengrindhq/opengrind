/**
 * @param {number[]} nums
 * @return {number}
 */
function jump(nums) {
    let jumps = 0, reach = 0, edge = 0;
    for (let i = 0; i + 1 < nums.length; i++) {
        edge = Math.max(edge, i + nums[i]);
        if (i === reach) {
            jumps++;
            reach = edge;
        }
    }
    return jumps;
}
