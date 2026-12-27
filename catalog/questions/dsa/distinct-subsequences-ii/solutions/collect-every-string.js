function distinctSubsequences(s) {
    const MOD = 1000000007;
    const seen = new Set([""]); // start with the empty string, so a letter alone has something to be added to
    for (const ch of s) {
        const made = new Set();
        for (const t of seen) made.add(t + ch);
        for (const t of made) seen.add(t); // a set keeps one copy of a string made twice
    }
    return (seen.size - 1) % MOD;
}
