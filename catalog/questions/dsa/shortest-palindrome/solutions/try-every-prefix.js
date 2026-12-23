function shortestPalindrome(s) {
    const n = s.length;
    for (let k = n; k >= 0; k--) {
        let lo = 0, hi = k - 1;
        while (lo < hi && s[lo] === s[hi]) {
            lo++;
            hi--;
        }
        if (lo >= hi) return [...s.slice(k)].reverse().join("") + s;
    }
    return s;
}
