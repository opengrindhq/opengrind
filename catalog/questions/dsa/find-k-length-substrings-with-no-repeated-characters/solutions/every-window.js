function countDistinctKSubstrings(s, k) {
    let total = 0;
    for (let start = 0; start + k <= s.length; start++) {
        const window = s.slice(start, start + k);
        const letters = new Set(window);
        if (letters.size === k) total++;
    }
    return total;
}
