function findScore(nums) {
    const n = nums.length;
    const marked = new Array(n).fill(false);
    let score = 0;
    while (!marked.every(Boolean)) {
        let best = -1;
        for (let i = 0; i < n; i++) {
            if (!marked[i] && (best === -1 || nums[i] < nums[best])) {
                best = i;
            }
        }
        score += nums[best];
        for (let j = Math.max(0, best - 1); j <= Math.min(n - 1, best + 1); j++) {
            marked[j] = true;
        }
    }
    return score;
}
