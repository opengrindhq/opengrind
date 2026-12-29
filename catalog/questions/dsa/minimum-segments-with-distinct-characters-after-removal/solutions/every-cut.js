function minSegments(s) {
    let best = Infinity;
    // A letter that isn't in s deletes nothing, so it never does better than one that is.
    for (const letter of new Set(s)) {
        const t = s.split(letter).join('');
        // plans[i]: the first i letters of t, cut into the fewest segments
        const plans = [[]];
        for (let i = 1; i <= t.length; i++) {
            let shortest = null;
            for (let j = 0; j < i; j++) {
                // The last segment runs from j to i. Keep it only when its letters all differ.
                const segment = t.slice(j, i);
                if (new Set(segment).size !== segment.length) continue;
                if (shortest === null || plans[j].length + 1 < shortest.length) {
                    shortest = [...plans[j], segment];
                }
            }
            plans.push(shortest);
        }
        const plan = plans[t.length];
        const count = plan.length;
        best = Math.min(best, count);
    }
    return best;
}
