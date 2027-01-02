function maxMinIntervalScore(values) {
    const n = values.length;
    // The score only changes when an end passes a value, so the values are enough to try as ends.
    const ends = [...new Set(values)].sort((a, b) => a - b);
    // One more end past the largest value, so an interval can also hold nothing.
    ends.push(ends[ends.length - 1] + 1);
    let best = -n, worst = n;
    for (let i = 0; i < ends.length; i++) {
        for (let j = i; j < ends.length; j++) {
            const x = ends[i], y = ends[j];
            let inside = 0;
            for (const value of values) {
                if (x <= value && value <= y) inside++;
            }
            const outside = n - inside;
            const score = inside - outside;
            best = Math.max(best, score);
            worst = Math.min(worst, score);
        }
    }
    return [best, worst];
}
