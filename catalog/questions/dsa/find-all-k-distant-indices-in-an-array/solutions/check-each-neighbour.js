function findKDistantIndices(nums, key, k) {
    const n = nums.length;
    const answer = [];
    for (let i = 0; i < n; i++) {
        const start = Math.max(0, i - k);
        const end = Math.min(n - 1, i + k);
        for (let j = start; j <= end; j++) {
            if (nums[j] === key) {
                answer.push(i);
                break;
            }
        }
    }
    return answer;
}
