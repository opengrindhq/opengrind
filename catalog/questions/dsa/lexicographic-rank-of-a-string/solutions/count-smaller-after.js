function lexicographicRank(s) {
    const n = s.length;
    const fact = [1];
    for (let k = 1; k <= n; k++) fact[k] = fact[k - 1] * k;
    let rank = 0;
    for (let i = 0; i < n; i++) {
        let smaller = 0;
        for (let j = i + 1; j < n; j++) if (s[j] < s[i]) smaller++;
        rank += smaller * fact[n - 1 - i];
    }
    return rank + 1;
}
