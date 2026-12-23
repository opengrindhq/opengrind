function countDistinctSubstrings(s) {
    const seen = new Set();
    const n = s.length;
    for (let start = 0; start < n; start++) {
        for (let end = start + 1; end <= n; end++) {
            const text = s.slice(start, end);
            seen.add(text);
        }
    }
    return seen.size + 1; // the empty substring
}
