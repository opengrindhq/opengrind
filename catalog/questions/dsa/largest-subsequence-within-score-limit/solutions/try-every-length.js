function longestWithinLimit(values, limit) {
    const n = values.length;
    // From the longest down: the first length that fits is the largest that does.
    for (let length = n; length > 0; length--) {
        // What each position costs when this many are chosen.
        const costs = values.map((value, i) => length * (i + 1) + value);
        const cheapest = [...costs].sort((a, b) => a - b).slice(0, length);
        let total = 0;
        for (const cost of cheapest) {
            total += cost;
        }
        if (total <= limit) {
            return length;
        }
    }
    return 0;
}
