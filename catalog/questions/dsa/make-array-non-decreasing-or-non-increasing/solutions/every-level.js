function minOperations(nums) {
    function cost(levels) {
        const best = new Array(levels.length).fill(0); // best[j]: fewest moves so far, with no number past levels[j]
        for (const x of nums) {
            for (let j = 0; j < levels.length; j++) {
                const above = best[j];
                const moves = Math.abs(levels[j] - x);
                const ending = above + moves; // x ends exactly on this level
                best[j] = ending;
                if (j > 0 && best[j - 1] < ending) best[j] = best[j - 1]; // x ends on an earlier level
            }
        }
        return best[best.length - 1];
    }
    const levels = [...new Set(nums)].sort((a, b) => a - b);
    const up = cost(levels);
    const down = cost(levels.reverse());
    return Math.min(up, down);
}
