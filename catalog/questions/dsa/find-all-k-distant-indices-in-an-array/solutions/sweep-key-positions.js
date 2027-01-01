function findKDistantIndices(nums, key, k) {
    const n = nums.length;
    const keyPositions = [];
    for (let j = 0; j < n; j++) {
        if (nums[j] === key) {
            keyPositions.push(j);
        }
    }
    const answer = [];
    let p = 0;
    for (let i = 0; i < n; i++) {
        const start = Math.max(0, i - k);
        const end = Math.min(n - 1, i + k);
        while (p < keyPositions.length && keyPositions[p] < start) {
            p++;
        }
        if (p < keyPositions.length && keyPositions[p] <= end) {
            answer.push(i);
        }
    }
    return answer;
}
