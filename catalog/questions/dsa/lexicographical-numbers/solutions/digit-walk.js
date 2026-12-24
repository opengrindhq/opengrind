function lexicalOrder(n) {
    const out = [];

    function visit(number) {
        out.push(number);
        for (let digit = 0; digit < 10; digit++) {
            const child = number * 10 + digit;
            if (child > n) break;
            visit(child);
        }
    }

    for (let first = 1; first <= Math.min(9, n); first++) visit(first);
    return out;
}
