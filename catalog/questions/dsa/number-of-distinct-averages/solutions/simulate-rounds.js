function distinctAverages(nums) {
    const n = nums.length;
    const taken = new Array(n).fill(false);
    const averages = new Set();
    for (let count = 0; count < n / 2; count++) {
        let lowAt = -1;
        let highAt = -1;
        for (let i = 0; i < n; i++) {
            if (taken[i]) continue;
            if (lowAt < 0 || nums[i] < nums[lowAt]) lowAt = i;
            // A tie goes to the later position, so equal values still give two positions.
            if (highAt < 0 || nums[i] >= nums[highAt]) highAt = i;
        }
        const low = nums[lowAt];
        const high = nums[highAt];
        taken[lowAt] = taken[highAt] = true;
        const average = (low + high) / 2;
        averages.add(average);
    }
    return averages.size;
}
