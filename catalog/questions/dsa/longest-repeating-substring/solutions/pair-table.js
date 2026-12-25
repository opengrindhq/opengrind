function longestRepeatingSubstring(s) {
    const n = s.length;
    let best = 0;
    let nextRow = new Array(n + 1).fill(0);
    for (let i = n - 1; i >= 0; i--) {
        const cur = new Array(n + 1).fill(0);
        for (let j = i + 1; j < n; j++) {
            // How far the starts one letter later match.
            const before = nextRow[j + 1];
            if (s[i] === s[j]) {
                cur[j] = before + 1;
                best = Math.max(best, cur[j]);
            }
        }
        nextRow = cur;
    }
    return best;
}
