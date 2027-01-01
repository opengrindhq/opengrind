function countZeroSquareSubstrings(s) {
    const n = s.length;
    const prefix = new Array(n + 1).fill(0);
    let seen = 0;
    for (let i = 0; i < n; i++) {
        if (s[i] === '1') seen++;
        prefix[i + 1] = seen;
    }
    let total = 0;
    for (let k = 1; k <= n; k++) {
        const zeros = k * k;
        const length = k + zeros;
        if (length > n) break;
        for (let start = 0; start + length <= n; start++) {
            const end = start + length;
            const ones = prefix[end] - prefix[start];
            if (ones === k) total++;
        }
    }
    return total;
}
