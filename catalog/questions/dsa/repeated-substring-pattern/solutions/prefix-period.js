function repeatedSubstringPattern(s) {
    const n = s.length;
    const border = new Array(n).fill(0);
    let k = 0;
    for (let i = 1; i < n; i++) {
        while (k > 0 && s[i] !== s[k]) {
            k = border[k - 1];
        }
        if (s[i] === s[k]) {
            k++;
        }
        border[i] = k;
    }
    const period = n - border[n - 1];
    const spare = n % period;
    return border[n - 1] > 0 && spare === 0;
}
