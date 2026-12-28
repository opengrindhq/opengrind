function countSubstrings(s, t) {
    const n = s.length, m = t.length;
    // before[i][j]: how many letters match directly left of s[i] and t[j].
    const before = Array.from({ length: n + 1 }, () => new Array(m + 1).fill(0));
    for (let i = 1; i <= n; i++) {
        for (let j = 1; j <= m; j++) {
            if (s[i - 1] === t[j - 1]) before[i][j] = before[i - 1][j - 1] + 1;
        }
    }
    // after[i][j]: how many letters match starting at s[i] and t[j].
    const after = Array.from({ length: n + 1 }, () => new Array(m + 1).fill(0));
    for (let i = n - 1; i >= 0; i--) {
        for (let j = m - 1; j >= 0; j--) {
            if (s[i] === t[j]) after[i][j] = after[i + 1][j + 1] + 1;
        }
    }
    let total = 0;
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < m; j++) {
            if (s[i] !== t[j]) {
                const starts = before[i][j] + 1;       // begin at the difference, or up to before[i][j] letters earlier
                const ends = after[i + 1][j + 1] + 1;  // end at the difference, or that many letters later
                const pairs = starts * ends;
                total += pairs;
            }
        }
    }
    return total;
}
