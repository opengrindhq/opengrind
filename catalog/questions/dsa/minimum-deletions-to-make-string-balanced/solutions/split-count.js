function minimumDeletions(s) {
    const n = s.length;
    let best = n;
    for (let split = 0; split <= n; split++) {
        // Before the split only a's may stay, and from the split on only b's may stay.
        let bLeft = 0;
        let aRight = 0;
        for (let i = 0; i < n; i++) {
            if (i < split && s[i] === "b") {
                bLeft++;
            }
            if (i >= split && s[i] === "a") {
                aRight++;
            }
        }
        const cost = bLeft + aRight;
        best = Math.min(best, cost);
    }
    return best;
}
