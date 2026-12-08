function queryString(s, n) {
    let longest = 0;
    while (2 ** longest <= n) longest++;
    const found = new Set();
    for (let i = 0; i < s.length; i++) {
        if (s[i] !== "1") continue;
        let value = 0;
        for (let j = i; j < s.length && j - i < longest; j++) {
            value = value * 2 + (s[j] === "1" ? 1 : 0);
            if (value > n) break;
            found.add(value);
        }
    }
    return found.size === n;
}
