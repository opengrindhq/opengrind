function hasSpecialSubstring(s, k) {
    let start = 0;
    for (let i = 1; i <= s.length; i++) {
        if (i === s.length || s[i] !== s[start]) {
            const length = i - start;
            if (length === k) {
                return true;
            }
            start = i;
        }
    }
    return false;
}
