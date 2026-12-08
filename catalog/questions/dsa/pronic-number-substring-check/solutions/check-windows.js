function hasPronicSubstring(s) {
    const n = s.length;
    for (let start = 0; start < n; start++) {
        let value = 0;
        for (let end = start; end < Math.min(n, start + 9); end++) {
            value = value * 10 + (s.charCodeAt(end) - 48);
            if (value === 0) continue;
            const m = 4 * value + 1;
            const root = Math.round(Math.sqrt(m));
            if (root * root === m) return true;
        }
    }
    return false;
}
