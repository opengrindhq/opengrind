function countSubstrings(s) {
    const n = s.length;
    let total = 0;
    // Even centers sit on a letter; odd centers sit between two letters.
    for (let center = 0; center < 2 * n - 1; center++) {
        let lo = Math.floor(center / 2);
        let hi = lo + (center % 2);
        while (lo >= 0 && hi < n && s[lo] === s[hi]) {
            total++;
            lo--;
            hi++;
        }
    }
    return total;
}
