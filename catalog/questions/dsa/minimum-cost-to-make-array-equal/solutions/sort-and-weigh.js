/**
 * @param {number[]} nums
 * @param {number[]} cost
 * @return {number}
 */
function minCost(nums, cost) {
    const n = nums.length;
    const order = nums.map((_, i) => i).sort((a, b) => nums[a] - nums[b]);
    let total = 0;
    for (const weight of cost) {
        total += weight;
    }
    let running = 0;
    let target = nums[order[0]];
    for (const i of order) {
        running += cost[i];
        if (2 * running >= total) {
            target = nums[i];
            break;
        }
    }
    let answer = 0;
    for (let i = 0; i < n; i++) {
        answer += cost[i] * Math.abs(nums[i] - target);
    }
    return answer;
}
