function parityLabelsSorted(nums) {
    let zeros = 0;
    for (const x of nums) {
        if (x % 2 === 0) zeros++;
    }
    return nums.map((_, i) => (i < zeros ? 0 : 1));
}
