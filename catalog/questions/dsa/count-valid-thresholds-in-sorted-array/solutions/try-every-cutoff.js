function countValidThresholds(complexities, a, b) {
    let highest = complexities[0];
    for (const value of complexities) highest = Math.max(highest, value);
    let count = 0;
    // Below 1 nothing is below the cutoff, and past the highest value nothing is at or above it.
    for (let cutoff = 1; cutoff <= highest; cutoff++) {
        let below = 0;
        for (const value of complexities) {
            if (value < cutoff) below++;
        }
        const rest = complexities.length - below;
        if (below === b && rest === a) count++;
    }
    return count;
}
