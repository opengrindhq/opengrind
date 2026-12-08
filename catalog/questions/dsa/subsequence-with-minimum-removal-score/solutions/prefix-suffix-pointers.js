function minimumScore(s, t) {
    const n = s.length, m = t.length;

    // pre[a] is the earliest position in s where the first a characters of t can end.
    const pre = [-1];
    let p = 0;
    for (let a = 0; a < m; a++) {
        while (p < n && s[p] !== t[a]) p++;
        if (p === n) break;
        pre.push(p);
        p++;
    }

    // suf[b] is the latest position in s where t[b:] can start, or -2 if it cannot fit at all.
    const suf = new Array(m + 1).fill(-2);
    suf[m] = n;
    p = n - 1;
    for (let b = m - 1; b >= 0; b--) {
        while (p >= 0 && s[p] !== t[b]) p--;
        if (p < 0) break;
        suf[b] = p;
        p--;
    }

    // Keep t[:a] and t[b:], delete t[a:b]. Both a and the smallest valid b only move right.
    let best = m, b = 0;
    for (let a = 0; a < pre.length; a++) {
        b = Math.max(b, a);
        while (suf[b] <= pre[a]) b++;
        best = Math.min(best, b - a);
    }
    return best;
}
