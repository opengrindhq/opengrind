function findMaxK(nums) {
    const seen = new Set(nums);
    let best = -1;
    for (const x of nums) {
        // Only positive values count as k, and each one needs its negative in the list.
        if (x > 0 && seen.has(-x) && x > best) best = x;
    }
    return best;
}
