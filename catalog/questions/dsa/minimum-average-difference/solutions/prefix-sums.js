function minimumAverageDifference(nums) {
    const n = nums.length;
    let totalSum = 0n;
    for (let i = 0; i < n; i++) {
        totalSum += BigInt(nums[i]);
    }

    let leftSum = 0n;
    let minDiff = null;
    let bestIndex = 0;
    const nBig = BigInt(n);

    for (let i = 0; i < n; i++) {
        const iBig = BigInt(i);
        leftSum += BigInt(nums[i]);
        const rightSum = totalSum - leftSum;

        const leftAvg = leftSum / (iBig + 1n);
        const rightCount = nBig - iBig - 1n;
        const rightAvg = rightCount > 0n ? (rightSum / rightCount) : 0n;

        let diff = leftAvg - rightAvg;
        if (diff < 0n) diff = -diff;

        if (minDiff === null || diff < minDiff) {
            minDiff = diff;
            bestIndex = i;
        }
    }
    return bestIndex;
}
