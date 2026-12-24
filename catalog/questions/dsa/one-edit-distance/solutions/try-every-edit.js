function oneEditDistance(s, t) {
    let n = s.length, m = t.length;
    if (Math.abs(n - m) > 1) return false;
    if (n > m) {
        [s, t] = [t, s];
        [n, m] = [m, n];
    }
    if (n === m) {
        // Try each position k as the one replacement: every other position must match.
        for (let k = 0; k < n; k++) {
            let x = 0;
            while (x < n && (x === k || s[x] === t[x])) x++;
            if (x === n && s[k] !== t[k]) return true;
        }
        return false;
    }
    // t has one extra character: try dropping each one, and compare what is kept with s.
    for (let k = 0; k < m; k++) {
        let x = 0;
        while (x < n) {
            const kept = x < k ? t[x] : t[x + 1];
            if (kept !== s[x]) break;
            x++;
        }
        if (x === n) return true;
    }
    return false;
}
