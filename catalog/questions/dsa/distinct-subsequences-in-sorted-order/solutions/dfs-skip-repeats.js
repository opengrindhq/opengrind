function distinctSubsequencesSorted(s) {
    const results = [];
    function build(start, chosen) {
        results.push(chosen);
        const tried = new Set();
        for (let i = start; i < s.length; i++) {
            if (tried.has(s[i])) continue;
            tried.add(s[i]);
            build(i + 1, chosen + s[i]);
        }
    }
    build(0, '');
    results.sort();
    return results;
}
