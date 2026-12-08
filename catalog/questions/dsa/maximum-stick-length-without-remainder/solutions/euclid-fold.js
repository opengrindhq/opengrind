function maxStickLength(lengths) {
    let best = 0;
    for (const x of lengths) {
        let a = best, b = x;
        while (b !== 0) {
            const t = a % b;
            a = b;
            b = t;
        }
        best = a;
    }
    return best;
}
