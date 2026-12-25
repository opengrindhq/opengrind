function concatenatedBinary(n) {
    const MOD = 1000000007;
    const pieces = [];
    for (let i = 1; i <= n; i++) {
        const piece = i.toString(2);
        pieces.push(piece);
    }
    const joined = pieces.join("");
    // The whole value doesn't fit a number, so read the string digit by digit and keep only the remainder.
    let value = 0;
    for (let k = 0; k < joined.length; k++) {
        value = (value * 2 + (joined[k] === "1" ? 1 : 0)) % MOD;
    }
    return value;
}
