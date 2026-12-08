function countZeroSquareSubstrings(s) {
    const n = s.length;
    const prefix = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) prefix[i + 1] = prefix[i] + (s[i] === '1' ? 1 : 0);
    let total = 0;
    for (let k = 1; k * (k + 1) <= n; k++) {
        const length = k * (k + 1);
        for (let start = 0; start + length <= n; start++)
            if (prefix[start + length] - prefix[start] === k) total++;
    }
    return total;
}
