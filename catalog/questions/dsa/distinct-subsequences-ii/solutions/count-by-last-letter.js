function distinctSubsequences(s) {
    const MOD = 1000000007;
    const ends = new Array(26).fill(0);
    for (const ch of s) {
        let total = 0;
        for (const e of ends) total += e;
        ends[ch.charCodeAt(0) - 97] = (total + 1) % MOD;
    }
    let answer = 0;
    for (const e of ends) answer += e;
    return answer % MOD;
}
