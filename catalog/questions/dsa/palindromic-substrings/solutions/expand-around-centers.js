function countSubstrings(s) {
    const n = s.length;
    let total = 0;
    // Middle 2k is letter k; middle 2k+1 is the gap between letters k and k+1.
    for (let center = 0; center < 2 * n - 1; center++) {
        const left = Math.floor(center / 2);
        const right = left + (center % 2);
        let lo = left, hi = right;
        let found = 0;  // palindromes with this middle
        while (lo >= 0 && hi < n && s[lo] === s[hi]) {
            found++;
            lo--;
            hi++;
        }
        total += found;
    }
    return total;
}
