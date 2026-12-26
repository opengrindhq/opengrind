function smallestRangeI(nums, k) {
    let smallest = nums[0];
    let largest = nums[0];
    for (const value of nums) {
        smallest = Math.min(smallest, value);
        largest = Math.max(largest, value);
    }
    // The smallest value can rise by k at most, and the largest can drop by k at most.
    const raised = smallest + k;
    const lowered = largest - k;
    const gap = lowered - raised;
    // Below zero, the two have passed each other, so every value can become the same number.
    const answer = Math.max(0, gap);
    return answer;
}
