function longestSquareStreak(nums) {
    const n = nums.length;
    let best = -1;
    // Each bit of picked says whether one value of the list is in the group.
    for (let picked = 1; picked < 2 ** n; picked++) {
        const values = nums.filter((_, i) => Math.floor(picked / 2 ** i) % 2 === 1);
        const size = values.length;
        if (size < 2) continue;
        values.sort((a, b) => a - b);
        let works = true;
        for (let k = 0; k + 1 < size; k++) {
            const square = values[k] * values[k];
            if (values[k + 1] !== square) works = false;
        }
        if (works) best = Math.max(best, size);
    }
    return best;
}
