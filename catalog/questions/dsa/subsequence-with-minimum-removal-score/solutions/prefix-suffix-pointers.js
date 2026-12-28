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

    // Keep t[:a] and t[b:], delete t[a:b]. Both a and the smallest valid b only move right.
    let best = m, b = 0;
    for (let a = 0; a < pre.length; a++) {
        const end = pre[a];
        b = Math.max(b, a);
        let start = suf[b];
        while (start <= end) {
            b++;
            start = suf[b];
        }
        const gap = b - a;
        best = Math.min(best, gap);
    }
    return best;
}
