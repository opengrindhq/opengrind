function nearestPalindromic(n) {
    const length = n.length;
    const x = BigInt(n);
    const half = Math.floor((length + 1) / 2);
    const pow10 = (k) => 10n ** BigInt(k);
    // The all-nines number one digit shorter, and the one-with-zeros number one digit longer.
    const candidates = new Set([pow10(length - 1) - 1n, pow10(length) + 1n]);
    const prefix = BigInt(n.slice(0, half));
    for (let p = prefix - 1n; p <= prefix + 1n; p++) {
        const s = p.toString();
        if (s.length !== half) continue;
        const rest = length % 2 === 1 ? s.slice(0, -1) : s;
        candidates.add(BigInt(s + [...rest].reverse().join("")));
    }
    candidates.delete(x);
    const gap = (c) => (c > x ? c - x : x - c);
    let best = null;
    for (const c of candidates) {
        if (best === null || gap(c) < gap(best) || (gap(c) === gap(best) && c < best)) best = c;
    }
    return best.toString();
}
