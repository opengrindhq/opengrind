function minimumLength(s) {
    const count = new Map();
    for (const ch of s) {
        count.set(ch, (count.get(ch) || 0) + 1);
    }
    let total = 0;
    // An odd count keeps one copy, an even count keeps two.
    for (const c of count.values()) {
        total += c % 2 === 1 ? 1 : 2;
    }
    return total;
}
