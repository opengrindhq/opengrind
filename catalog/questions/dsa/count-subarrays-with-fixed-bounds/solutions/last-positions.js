function countSubarrays(nums, minK, maxK) {
    let total = 0;
    let bad = -1;      // last index holding a value outside the bounds
    let lastMin = -1;  // last index holding minK
    let lastMax = -1;  // last index holding maxK
    for (let r = 0; r < nums.length; r++) {
        const x = nums[r];
        if (x < minK || x > maxK) bad = r;
        if (x === minK) lastMin = r;
        if (x === maxK) lastMax = r;
        // Runs ending at r start after bad, and no later than the earlier of the two bound positions.
        const earliest = Math.min(lastMin, lastMax);
        const starts = Math.max(0, earliest - bad);
        total += starts;
    }
    return total;
}
