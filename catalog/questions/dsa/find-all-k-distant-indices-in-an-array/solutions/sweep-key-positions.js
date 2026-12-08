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
        while (p < keyPositions.length && keyPositions[p] < i - k) {
            p++;
        }
        if (p < keyPositions.length && keyPositions[p] <= i + k) {
            answer.push(i);
        }
    }
    return answer;
}
