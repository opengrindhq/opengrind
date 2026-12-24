function numDecodings(s) {
    const MOD = 1000000007;
    // How many letters c can be on its own.
    const single = (c) => (c === '*' ? 9 : (c === '0' ? 0 : 1));
    // How many codes from 10 to 26 the two characters p and c can make.
    const pair = (p, c) => {
        if (p === '1') return c === '*' ? 9 : 1;
        if (p === '2') return c === '*' ? 6 : (c <= '6' ? 1 : 0);
        if (p === '*') return c === '*' ? 15 : (c <= '6' ? 2 : 1);
        return 0;
    };
    // prev1: the ways for the characters so far. prev2: the ways without the last of them.
    let prev2 = 1, prev1 = single(s[0]);
    for (let i = 1; i < s.length; i++) {
        const p = s[i - 1], c = s[i];  // the last two characters
        const alone = single(c);       // the last piece is c on its own
        const paired = pair(p, c);     // the last piece is p and c together
        const cur = (alone * prev1 + paired * prev2) % MOD;
        prev2 = prev1;
        prev1 = cur;
    }
    return prev1;
}
