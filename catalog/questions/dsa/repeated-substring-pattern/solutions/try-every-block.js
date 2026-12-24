function repeatedSubstringPattern(s) {
    const n = s.length;
    for (let k = 1; k <= Math.floor(n / 2); k++) {
        const overlap = n - k;  // letters of s that lie over a copy of s moved k places
        let same = 0;
        const spare = n % k;
        if (spare === 0) {
            while (same < overlap && s[k + same] === s[same]) {
                same++;
            }
            if (same === overlap) {
                return true;
            }
        }
    }
    return false;
}
