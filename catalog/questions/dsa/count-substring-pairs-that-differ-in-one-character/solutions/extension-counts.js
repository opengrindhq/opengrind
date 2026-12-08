function countSubstrings(s, t) {
    const n = s.length, m = t.length;
    const before = Array.from({ length: n + 1 }, () => new Array(m + 1).fill(0));
    for (let i = 1; i <= n; i++) {
        for (let j = 1; j <= m; j++) {
            if (s[i - 1] === t[j - 1]) before[i][j] = before[i - 1][j - 1] + 1;
        }
    }
    const after = Array.from({ length: n + 1 }, () => new Array(m + 1).fill(0));
    for (let i = n - 1; i >= 0; i--) {
        for (let j = m - 1; j >= 0; j--) {
            if (s[i] === t[j]) after[i][j] = after[i + 1][j + 1] + 1;
        }
    }
    let total = 0;
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < m; j++) {
            if (s[i] !== t[j]) total += (before[i][j] + 1) * (after[i + 1][j + 1] + 1);
        }
    }
    return total;
}
