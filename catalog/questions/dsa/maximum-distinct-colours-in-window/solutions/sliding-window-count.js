function maxDistinctColours(colours, k) {
    const counts = new Map();  // each colour in the run -> how many balls have it
    let best = 0;
    for (let i = 0; i < colours.length; i++) {
        const colour = colours[i];
        counts.set(colour, (counts.get(colour) || 0) + 1);
        if (i >= k) {
            const gone = i - k;  // the ball that leaves the run
            const old = colours[gone];
            counts.set(old, counts.get(old) - 1);
            if (counts.get(old) === 0) counts.delete(old);  // the last ball of this colour left
        }
        if (i >= k - 1) {
            const distinct = counts.size;
            const reach = Math.min(k, distinct + 1);
            best = Math.max(best, reach);
        }
    }
    return best;
}
