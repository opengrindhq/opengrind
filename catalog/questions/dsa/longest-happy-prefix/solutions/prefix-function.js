function longestPrefix(s) {
    const n = s.length;
    const best = new Array(n).fill(0);
    let k = 0;
    for (let i = 1; i < n; i++) {
        while (k > 0 && s[i] !== s[k]) {
            k = best[k - 1];
        }
        if (s[i] === s[k]) {
            k++;
        }
        best[i] = k;
    }
    return s.slice(0, best[n - 1]);
}
