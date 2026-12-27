function distinctSubsequences(s) {
    const MOD = 1000000007;
    // ends[k] is how many different strings so far end with letter k (a is 0).
    const ends = new Array(26).fill(0);
    for (const ch of s) {
        const k = ch.charCodeAt(0) - 97;
        let total = 1; // the empty string
        for (const e of ends) total += e;
        total %= MOD;
        // Each of them gains this letter. That makes every string ending in it, the old ones
        // included, so the old count is replaced.
        ends[k] = total;
    }
    let answer = 0;
    for (const e of ends) answer += e;
    return answer % MOD;
}
