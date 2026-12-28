function smallestSubarrays(nums) {
    const n = nums.length;
    const answer = new Array(n).fill(1);
    const nearest = new Array(30).fill(-1);  // per bit: the nearest index at or after the current one that has the bit set
    for (let i = n - 1; i >= 0; i--) {
        for (let b = 0; b < 30; b++) {
            if (((nums[i] >> b) & 1) === 1) nearest[b] = i;
        }
        let far = i;
        for (let b = 0; b < 30; b++) far = Math.max(far, nearest[b]);
        const length = far - i + 1;
        answer[i] = length;
    }
    return answer;
}
