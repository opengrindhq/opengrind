function shiftString(s, shifts) {
    const n = s.length;
    let net = 0; // right moves add, left moves take away
    for (const [direction, amount] of shifts) {
        if (direction === 1) {
            net += amount;
        } else {
            net -= amount;
        }
    }
    const k = ((net % n) + n) % n; // % keeps the minus sign, so add n and reduce again
    const cut = n - k;
    const rotated = s.slice(cut) + s.slice(0, cut);
    return rotated;
}
