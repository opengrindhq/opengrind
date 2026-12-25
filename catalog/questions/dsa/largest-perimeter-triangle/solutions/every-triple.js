function largestPerimeter(nums) {
    let best = 0;
    const n = nums.length;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            for (let k = j + 1; k < n; k++) {
                const [shortest, mid, longest] = [nums[i], nums[j], nums[k]].sort((x, y) => x - y);
                const total = shortest + mid;
                if (total > longest) {
                    const perimeter = total + longest;
                    best = Math.max(best, perimeter);
                }
            }
        }
    }
    return best;
}
