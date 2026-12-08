function evaluateBinaryExpression(s) {
    if (s === null) return -1;
    let result = Number(s[0]);
    for (let i = 1; i + 1 < s.length; i += 2) {
        const bit = Number(s[i + 1]);
        const op = s[i];
        if (op === 'A') result &= bit;
        else if (op === 'B') result |= bit;
        else result ^= bit;
    }
    return result;
}
