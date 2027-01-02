function maxDiversity(values, k) {
    const n = values.length;

    // Best total for the values from start to the end, cut into exactly `parts` parts.
    function bestFrom(start, parts) {
        if (parts === 1) return new Set(values.slice(start)).size;
        let best = 0;
        const seen = new Set();
        // The next part is values[start..end-1]. Leave one value for each later part.
        for (let end = start + 1; end <= n - parts + 1; end++) {
            seen.add(values[end - 1]);
            const score = seen.size;
            best = Math.max(best, score + bestFrom(end, parts - 1));
        }
        return best;
    }

    return bestFrom(0, k);
}
