function findOccurrences(text, pattern) {
    const n = text.length, m = pattern.length;
    const found = [];
    if (m > n) return found;
    const base = 256, mod = 1000000007;
    let top = 1;
    for (let k = 1; k < m; k++) top = (top * base) % mod;
    let target = 0, window = 0;
    for (let k = 0; k < m; k++) {
        target = (target * base + pattern.charCodeAt(k)) % mod;
        window = (window * base + text.charCodeAt(k)) % mod;
    }
    for (let i = 0; i <= n - m; i++) {
        if (window === target && text.startsWith(pattern, i)) found.push(i);
        if (i + m < n) {
            const out = (text.charCodeAt(i) * top) % mod;
            window = ((window - out + mod) % mod * base + text.charCodeAt(i + m)) % mod;
        }
    }
    return found;
}
