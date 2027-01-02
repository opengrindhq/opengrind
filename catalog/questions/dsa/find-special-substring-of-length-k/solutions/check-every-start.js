function hasSpecialSubstring(s, k) {
    const n = s.length;
    for (let start = 0; start + k <= n; start++) {
        const end = start + k - 1;
        let same = 0;
        for (let i = start; i <= end; i++) {
            if (s[i] === s[start]) {
                same++;
            }
        }
        const before = start > 0 ? s[start - 1] : "";
        const after = end + 1 < n ? s[end + 1] : "";
        if (same === k && before !== s[start] && after !== s[start]) {
            return true;
        }
    }
    return false;
}
