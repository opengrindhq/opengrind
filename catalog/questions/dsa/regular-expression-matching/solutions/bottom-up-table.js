function isMatch(s, p) {
    const m = s.length, n = p.length;
    // ok[i][j]: does s from i onward match p from j onward?
    const ok = Array.from({ length: m + 1 }, () => new Array(n + 1).fill(false));
    ok[m][n] = true;
    for (let i = m; i >= 0; i--) {
        for (let j = n - 1; j >= 0; j--) {
            const first = i < m && (p[j] === s[i] || p[j] === '.');
            if (j + 1 < n && p[j + 1] === '*') {
                ok[i][j] = ok[i][j + 2] || (first && ok[i + 1][j]);
            } else {
                ok[i][j] = first && ok[i + 1][j + 1];
            }
        }
    }
    return ok[0][0];
}
