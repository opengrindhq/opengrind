function findScore(nums) {
    const n = nums.length;
    const order = nums.map((_, i) => i);
    order.sort((a, b) => nums[a] - nums[b] || a - b);
    const marked = new Array(n).fill(false);
    let score = 0;
    for (const i of order) {
        if (marked[i]) continue;
        score += nums[i];
        for (let j = Math.max(0, i - 1); j <= Math.min(n - 1, i + 1); j++) {
            marked[j] = true;
        }
    }
    return score;
}
