function movesToMakeZigzag(nums) {
    const n = nums.length;
    let best = Infinity;
    for (let lowStart = 0; lowStart <= 1; lowStart++) {
        // Each pattern starts from a fresh copy, since the moves below change it.
        const heights = [...nums];
        let total = 0;
        for (let i = lowStart; i < n; i += 2) {
            const neighbours = [];
            if (i > 0) neighbours.push(heights[i - 1]);
            if (i + 1 < n) neighbours.push(heights[i + 1]);
            if (neighbours.length > 0) {
                const smaller = Math.min(...neighbours);
                while (heights[i] >= smaller) {
                    heights[i]--;
                    total++;
                }
            }
        }
        best = Math.min(best, total);
    }
    return best;
}
