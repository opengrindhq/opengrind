function evaluateBinaryExpression(s) {
    if (s === null) return -1;
    while (s.length >= 3) {
        const left = Number(s[0]);
        const op = s[1];
        const bit = Number(s[2]);
        let value;
        if (op === 'A') value = left & bit;
        else if (op === 'B') value = left | bit;
        else value = left ^ bit;
        const rest = s.slice(3);
        s = String(value) + rest;
    }
    return Number(s[0]);
}
