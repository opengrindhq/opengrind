function shiftString(s, shifts) {
    const n = s.length;
    for (const [direction, amount] of shifts) {
        const k = amount % n; // full turns change nothing
        const cut = direction === 1 ? n - k : k;
        s = s.slice(cut) + s.slice(0, cut);
    }
    return s;
}
