function minimumScore(s, t) {
    const n = s.length, m = t.length;

    // pre[a] is the earliest position in s where the first a characters of t can end.
    const pre = [-1];
    let p = 0;
    for (let i = 0; i < m; i++) {
        while (p < n && s[p] !== t[i]) p++;
        if (p === n) break;
        pre.push(p);
        p++;
    }

    // suf[b] is the latest position in s where t[b:] can start, or -2 if it cannot fit at all.
    const suf = new Array(m + 1).fill(-2);
    suf[m] = n;
    let q = n - 1;
    for (let j = m - 1; j >= 0; j--) {
        while (q >= 0 && s[q] !== t[j]) q--;
        if (q < 0) break;
        suf[j] = q;
        q--;
    }

    // For each kept prefix, try every possible start of the kept suffix from the left, until one fits.
    let best = m;
    for (let a = 0; a < pre.length; a++) {
        const end = pre[a];
        for (let b = a; b <= m; b++) {
            const start = suf[b];
            if (start > end) {
                const gap = b - a;
                best = Math.min(best, gap);
                break;
            }
        }
    }
    return best;
}
