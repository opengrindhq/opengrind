function longestSquareStreak(nums) {
    const limit = 100000; // no value in the list is larger
    const present = new Set(nums);
    let best = -1;
    for (const start of present) {
        let value = start, length = 1;
        let square = value * value;
        while (square <= limit && present.has(square)) {
            value = square;
            length++;
            square = value * value;
        }
        if (length >= 2) best = Math.max(best, length);
    }
    return best;
}
