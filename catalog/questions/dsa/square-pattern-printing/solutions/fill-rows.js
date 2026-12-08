function squarePattern(n) {
    const digit = String(n);
    const rows = [];
    for (let r = 0; r < n; r++) {
        rows.push(digit.repeat(n));
    }
    return rows.join("\n");
}
