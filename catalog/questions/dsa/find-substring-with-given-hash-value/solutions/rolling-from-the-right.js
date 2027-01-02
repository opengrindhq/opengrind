function subStrHash(s, power, modulo, k, hashValue) {
    // BigInt keeps products of two values near 10^9 exact.
    const p = BigInt(power), m = BigInt(modulo), target = BigInt(hashValue);
    const value = (i) => BigInt(s.charCodeAt(i) - 96);
    const start = s.length - k;
    // Hash the last window in full, from its last letter back to its first.
    let h = 0n;
    for (let t = k - 1; t >= 0; t--) h = (h * p + value(start + t)) % m;
    // Weight of a window's last letter, the one that leaves when the window moves left.
    let top = 1n;
    for (let t = 1; t < k; t++) top = (top * p) % m;
    let found = -1;
    for (let i = start; i >= 0; i--) {
        if (i < start) {
            const leaving = i + k;
            const lost = value(leaving), gained = value(i);
            const share = (lost * top) % m;
            const kept = (h - share + m) % m;  // h - share can be below zero
            const rolled = kept * p + gained;
            h = rolled % m;
        }
        if (h === target) found = i;  // a later match starts further left, so it replaces this one
    }
    return found >= 0 ? s.slice(found, found + k) : "";
}
