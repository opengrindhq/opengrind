function findMaxK(nums) {
    const seen = new Set(nums);
    let best = -1;
    for (const x of nums) {
        const opposite = -x;
        // Only positive values count as k, and each one needs its opposite in the list.
        const found = x > 0 && seen.has(opposite);
        if (found && x > best) best = x;
    }
    return best;
}
