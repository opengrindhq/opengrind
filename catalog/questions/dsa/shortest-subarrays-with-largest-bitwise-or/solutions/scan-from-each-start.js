function smallestSubarrays(nums) {
    const n = nums.length;
    const answer = new Array(n).fill(1);
    for (let i = 0; i < n; i++) {
        let total = 0;  // the OR of everything from i to the end: the largest a run from i can reach
        for (let k = i; k < n; k++) total |= nums[k];
        let running = 0;
        for (let j = i; j < n; j++) {
            running |= nums[j];
            if (running === total) {
                const length = j - i + 1;
                answer[i] = length;
                break;
            }
        }
    }
    return answer;
}
