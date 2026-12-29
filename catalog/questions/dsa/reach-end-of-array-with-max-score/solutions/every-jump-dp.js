function findMaximumScore(nums) {
    const n = nums.length;
    const best = new Array(n).fill(0); // best[j]: the largest score for reaching index j
    for (let j = 1; j < n; j++) {
        const totals = []; // totals[i]: the score when the last jump goes from i to j
        let start = 0; // the start with the largest total
        for (let i = 0; i < j; i++) {
            totals.push(best[i] + (j - i) * nums[i]);
            if (totals[i] > totals[start]) start = i;
        }
        best[j] = totals[start];
    }
    return best[n - 1];
}
