function minimumAverageDifference(nums) {
    const n = nums.length;
    const sum = (part) => part.reduce((total, x) => total + x, 0);
    let minDiff = Infinity;
    let bestIndex = 0;

    for (let i = 0; i < n; i++) {
        const leftCount = i + 1;
        const rightCount = n - leftCount;
        // Copy out each part and add it up from scratch.
        const leftSum = sum(nums.slice(0, leftCount));
        const rightSum = sum(nums.slice(leftCount));

        const leftAvg = Math.floor(leftSum / leftCount);
        // The average of no numbers is 0.
        const rightAvg = rightCount > 0 ? Math.floor(rightSum / rightCount) : 0;

        const diff = Math.abs(leftAvg - rightAvg);
        if (diff < minDiff) {
            minDiff = diff;
            bestIndex = i;
        }
    }
    return bestIndex;
}
