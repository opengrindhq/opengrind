function xorLengthSum(nums) {
    const bits = 10;
    const count = Array.from({length: bits}, () => [1, 0]);
    const indexSum = Array.from({length: bits}, () => [0, 0]);
    let total = 0;
    let prefix = 0;
    for (let j = 1; j <= nums.length; j++) {
        prefix ^= nums[j - 1];
        for (let b = 0; b < bits; b++) {
            const v = (prefix >> b) & 1;
            const o = 1 - v;
            total += (1 << b) * (j * count[b][o] - indexSum[b][o]);
            count[b][v]++;
            indexSum[b][v] += j;
        }
    }
    return total;
}
