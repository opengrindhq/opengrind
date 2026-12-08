function minExtraChar(s, dictionary) {
    const words = new Set(dictionary);
    const n = s.length;
    const fewest = new Array(n + 1).fill(0);
    for (let i = 1; i <= n; i++) {
        fewest[i] = fewest[i - 1] + 1;
        for (let start = 0; start < i; start++) {
            if (words.has(s.slice(start, i))) {
                fewest[i] = Math.min(fewest[i], fewest[start]);
            }
        }
    }
    return fewest[n];
}
