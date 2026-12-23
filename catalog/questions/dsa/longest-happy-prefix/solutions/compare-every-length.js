function longestPrefix(s) {
    const n = s.length;
    for (let k = n - 1; k > 0; k--) {
        // Compare the prefix of length k with the suffix of length k, one letter at a time.
        const start = n - k;
        let same = 0;
        while (same < k && s[same] === s[start + same]) {
            same++;
        }
        if (same === k) {
            return s.slice(0, k);
        }
    }
    return "";
}
