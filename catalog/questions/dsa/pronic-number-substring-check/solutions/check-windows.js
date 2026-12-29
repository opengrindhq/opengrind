function hasPronicSubstring(s) {
    const n = s.length;
    for (let start = 0; start < n; start++) {
        let value = 0;
        for (let end = start; end < Math.min(n, start + 9); end++) {
            const digit = s.charCodeAt(end) - 48;
            value = value * 10 + digit;
            if (value === 0) continue;
            const m = 4 * value + 1;
            const root = Math.round(Math.sqrt(m));
            const square = root * root;
            if (square === m) return true;  // a full square only when value is N * (N + 1)
        }
    }
    return false;
}
