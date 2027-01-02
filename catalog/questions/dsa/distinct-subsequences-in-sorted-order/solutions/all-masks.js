function distinctSubsequencesSorted(s) {
    const n = s.length;
    const found = new Set();
    for (let mask = 0; mask < (1 << n); mask++) {
        // Digit i of the mask says whether to keep the letter at position i.
        const keep = [];
        for (let i = 0; i < n; i++) keep.push((mask >> i) & 1);
        let text = '';
        for (let i = 0; i < n; i++) {
            if (keep[i]) text += s[i];
        }
        found.add(text);
    }
    return [...found].sort();
}
