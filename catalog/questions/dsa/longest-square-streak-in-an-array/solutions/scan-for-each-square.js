function longestSquareStreak(nums) {
    const limit = 100000; // no value in the list is larger
    let best = -1;
    for (const start of nums) {
        let value = start, length = 1;
        while (value * value <= limit) {
            const square = value * value;
            // Each square is looked for by scanning the list from the front.
            const found = nums.includes(square);
            if (!found) break;
            value = square;
            length++;
        }
        if (length >= 2) best = Math.max(best, length);
    }
    return best;
}
