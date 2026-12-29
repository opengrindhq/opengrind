function minimizeSquaredGapsAfterOneInsertion(nums) {
    let total = 0, widest = 0;
    for (let i = 1; i < nums.length; i++) {
        const left = nums[i - 1], right = nums[i];
        const gap = Math.abs(right - left);
        const square = gap * gap;
        total += square;
        widest = Math.max(widest, gap);
    }
    // Cutting a gap in the middle saves half its square, rounded down, so the widest gap saves the most.
    const saving = Math.floor(widest * widest / 2);
    return total - saving;
}
