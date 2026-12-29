function countPairs(nums, k) {
    let count = 0;
    const n = nums.length;
    for (let i = 0; i + 1 < n; i++) {
        for (let j = i + 1; j < n; j++) {
            const xorValue = nums[i] ^ nums[j];
            const total = nums[i] + nums[j];
            let divisor = 0;
            if (xorValue < k) {
                for (let d = 2; d * d <= total; d++) {
                    if (total % d === 0) {
                        divisor = d;
                        break;
                    }
                }
                if (total >= 2 && divisor === 0) {
                    count++;
                }
            }
        }
    }
    return count;
}
