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
        running += cost[i]; // the prices at or below this value
        const above = total - running; // the prices above it
        // One step up would cost `running` more and save `above`.
        if (running >= above) {
            target = nums[i];
            break;
        }
    }
    let answer = 0;
    for (let i = 0; i < n; i++) {
        const distance = Math.abs(nums[i] - target);
        const piece = cost[i] * distance;
        answer += piece;
    }
    return answer;
}
