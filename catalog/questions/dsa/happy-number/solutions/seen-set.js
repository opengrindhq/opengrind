function isHappy(n) {
    const seen = new Set();
    while (n !== 1 && !seen.has(n)) {
        seen.add(n);
        const value = n;
        const squares = [...String(value)].map((d) => Number(d) ** 2);
        n = squares.reduce((total, square) => total + square, 0);
    }
    return n === 1;
}
