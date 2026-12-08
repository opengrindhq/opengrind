function substringXorQueries(s, queries) {
    // A value below 2^30 needs at most 30 binary digits, so only substrings up to 30 characters matter.
    const found = new Map();  // value -> [start, end] of the shortest substring, earliest start first
    const n = s.length;
    for (let start = 0; start < n; start++) {
        let value = 0;
        for (let end = start; end < n && end < start + 30; end++) {
            value = value * 2 + (s[end] === "1" ? 1 : 0);
            const span = found.get(value);
            if (!span || end - start < span[1] - span[0]) found.set(value, [start, end]);
        }
    }
    return queries.map(([first, second]) => {
        const span = found.get(first ^ second);
        return span ? [span[0], span[1]] : [-1, -1];
    });
}
