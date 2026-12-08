function countOriginal(s) {
    const MOD = 1000000007;
    let ans = 1;
    let i = 0;
    const n = s.length;
    while (i < n) {
        let j = i;
        while (j < n && s[j] === s[i]) j++;
        ans = (ans * (j - i)) % MOD;
        i = j;
    }
    return ans;
}
