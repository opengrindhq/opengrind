function lexicographicRank(s) {
    const n = s.length;
    const fact = [1];  // fact[k]: how many ways k letters can be ordered
    for (let k = 1; k <= n; k++) {
        const fewer = fact[k - 1];
        fact[k] = k * fewer;  // any of the k letters first, then the others in any order
    }
    let before = 0;
    for (let i = 0; i < n; i++) {
        const letter = s[i];
        let smaller = 0;
        for (let j = i + 1; j < n; j++) {
            if (s[j] < letter) smaller++;
        }
        const orders = fact[n - 1 - i];
        const added = smaller * orders;  // each smaller letter here, then the rest in any order
        before += added;
    }
    return before + 1;
}
