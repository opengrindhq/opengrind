function isKPalindrome(s, k) {
    const n = s.length;
    let nextRow = new Array(n).fill(0);
    for (let i = n - 1; i >= 0; i--) {
        const cur = new Array(n).fill(0);
        cur[i] = 1;
        for (let j = i + 1; j < n; j++) {
            if (s[i] === s[j]) {
                cur[j] = nextRow[j - 1] + 2;
            } else {
                cur[j] = Math.max(nextRow[j], cur[j - 1]);
            }
        }
        nextRow = cur;
    }
    return n - nextRow[n - 1] <= k;
}
