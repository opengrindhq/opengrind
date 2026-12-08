function maxTies(a, b) {
    let ties = 0;
    let last = -1;
    let prevA = 0, prevB = 0;
    for (let i = 0; i < a.length; i++) {
        const low = Math.max(prevA, prevB, last + 1);
        const high = Math.min(a[i], b[i]);
        if (high >= low) {
            ties += high - low + 1;
            last = high;
        }
        prevA = a[i];
        prevB = b[i];
    }
    return ties;
}
