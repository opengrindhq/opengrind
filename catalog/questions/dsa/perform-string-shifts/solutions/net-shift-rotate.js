function shiftString(s, shifts) {
    const n = s.length;
    let net = 0;
    for (const [direction, amount] of shifts) net += direction === 1 ? amount : -amount;
    const k = ((net % n) + n) % n;
    return s.slice(n - k) + s.slice(0, n - k);
}
