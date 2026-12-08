function oneEditDistance(s, t) {
    let n = s.length, m = t.length;
    if (Math.abs(n - m) > 1) return false;
    if (n > m) {
        [s, t] = [t, s];
        [n, m] = [m, n];
    }
    let i = 0;
    while (i < n && s[i] === t[i]) i++;
    if (i === n) return m === n + 1;
    let ps = n === m ? i + 1 : i;
    for (let pt = i + 1; ps < n; ps++, pt++) {
        if (s[ps] !== t[pt]) return false;
    }
    return true;
}
