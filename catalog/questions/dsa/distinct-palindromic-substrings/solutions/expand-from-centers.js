function palindromicSubstrings(s) {
    const found = new Set();
    const n = s.length;
    // An even center number sits on a letter; an odd one sits in the gap between two letters.
    for (let center = 0; center < 2 * n - 1; center++) {
        const left = Math.floor(center / 2);
        const right = left + center % 2;
        let lo = left, hi = right;
        while (lo >= 0 && hi < n && s[lo] === s[hi]) {
            found.add(s.slice(lo, hi + 1));
            lo--;
            hi++;
        }
    }
    return [...found].sort();
}
