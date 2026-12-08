function longestSquareStreak(nums) {
    const present = new Set(nums);
    let best = -1;
    for (const start of present) {
        let value = start, length = 1;
        while (value * value <= 100000 && present.has(value * value)) {
            value *= value;
            length++;
        }
        if (length >= 2) best = Math.max(best, length);
    }
    return best;
}
