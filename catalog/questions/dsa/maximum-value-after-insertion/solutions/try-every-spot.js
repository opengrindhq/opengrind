function maxValue(n, x) {
    const digit = String(x);
    const negative = n[0] === '-';
    const start = negative ? 1 : 0;
    let best = '';
    for (let i = start; i <= n.length; i++) {
        const candidate = n.slice(0, i) + digit + n.slice(i);
        // Every candidate has the same length, so comparing them as text compares their sizes.
        const better = negative ? candidate < best : candidate > best;
        if (best === '' || better) {
            best = candidate;
        }
    }
    return best;
}
