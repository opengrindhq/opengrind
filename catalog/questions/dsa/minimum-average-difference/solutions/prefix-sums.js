function minimumAverageDifference(nums) {
    const n = nums.length;
    let totalSum = 0n;
    for (let i = 0; i < n; i++) {
        totalSum += BigInt(nums[i]);
    }

    let leftSum = 0n;
    let minDiff = null;
    let bestIndex = 0;

    for (let i = 0; i < n; i++) {
        leftSum += BigInt(nums[i]);
        // What isn't on the left is on the right.
        const rightSum = totalSum - leftSum;
        const leftCount = BigInt(i + 1);
        const rightCount = BigInt(n) - leftCount;

        const leftAvg = leftSum / leftCount;
        // The average of no numbers is 0.
        const rightAvg = rightCount > 0n ? rightSum / rightCount : 0n;

        let diff = leftAvg - rightAvg;
        if (diff < 0n) diff = -diff;

        if (minDiff === null || diff < minDiff) {
            minDiff = diff;
            bestIndex = i;
        }
    }
    return bestIndex;
}
