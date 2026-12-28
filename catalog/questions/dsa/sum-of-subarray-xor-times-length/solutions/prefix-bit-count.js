function xorLengthSum(nums) {
    const bits = 10;  // values go up to 1000, which needs ten bits
    // Cut 0 comes before every value and holds 0, so each bit has seen one 0, at cut 0.
    const count = Array.from({length: bits}, () => [1, 0]);
    const indexSum = Array.from({length: bits}, () => [0, 0]);
    let prefix = 0;
    let total = 0;
    for (let j = 1; j <= nums.length; j++) {
        prefix ^= nums[j - 1];
        for (let b = 0; b < bits; b++) {
            const v = (prefix >> b) & 1;
            const o = 1 - v;
            const starts = count[b][o];
            if (starts > 0) {
                const startSum = indexSum[b][o];
                const lengths = starts * j - startSum;
                const worth = 1 << b;
                const added = lengths * worth;
                total += added;
            }
            count[b][v]++;
            indexSum[b][v] += j;
        }
    }
    return total;
}
