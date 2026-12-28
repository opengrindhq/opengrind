function waysToMakeFair(nums) {
    let totalEven = 0;
    let totalOdd = 0;
    for (let i = 0; i < nums.length; i++) {
        if (i % 2 === 0) totalEven += nums[i];
        else totalOdd += nums[i];
    }
    let leftEven = 0;
    let leftOdd = 0;
    let count = 0;
    for (let i = 0; i < nums.length; i++) {
        const value = nums[i];
        const rightEven = totalEven - leftEven - (i % 2 === 0 ? value : 0);
        const rightOdd = totalOdd - leftOdd - (i % 2 === 1 ? value : 0);
        // Values after position i move one place left, so their even and odd roles swap.
        const evenSum = leftEven + rightOdd;
        const oddSum = leftOdd + rightEven;
        if (evenSum === oddSum) count++;
        if (i % 2 === 0) leftEven += value;
        else leftOdd += value;
    }
    return count;
}
