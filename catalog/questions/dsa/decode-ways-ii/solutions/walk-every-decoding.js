function numDecodings(s) {
    const MOD = 1000000007;
    // The digits a character can stand for.
    const digits = (c) => (c === '*' ? [1, 2, 3, 4, 5, 6, 7, 8, 9] : [Number(c)]);
    let total = 0;
    const pending = [[0, '']]; // walks to go on with: where the next piece starts, and the pieces taken
    while (pending.length > 0) {
        const [i, path] = pending.pop();
        if (i === s.length) {
            total++; // every character is used: path is one decoding
            continue;
        }
        const firsts = digits(s[i]);
        for (const a of firsts) {
            if (a !== 0) pending.push([i + 1, `${path}${a} `]); // the piece is one character
        }
        if (i + 1 < s.length) {
            const seconds = digits(s[i + 1]);
            for (const a of firsts) {
                for (const b of seconds) {
                    const code = a * 10 + b;
                    if (10 <= code && code <= 26) pending.push([i + 2, `${path}${code} `]); // the piece is a pair
                }
            }
        }
    }
    return total % MOD;
}
