function oneEditDistance(s, t) {
    let n = s.length, m = t.length;
    if (Math.abs(n - m) > 1) return false;
    if (n > m) {
        [s, t] = [t, s];
        [n, m] = [m, n];
    }
    let i = 0;
    while (i < n) {
        const a = s[i], b = t[i];
        if (a !== b) break;
        i++;
    }
    // s is a prefix of t: one edit only if t has one extra character at the end.
    if (i === n) return m === n + 1;
    // Same length: skip the mismatch in both. Otherwise skip it in the longer string only.
    let ps = n === m ? i + 1 : i;
    for (let pt = i + 1; ps < n; ps++, pt++) {
        const c = s[ps], d = t[pt];
        if (c !== d) return false;
    }
    return true;
}
