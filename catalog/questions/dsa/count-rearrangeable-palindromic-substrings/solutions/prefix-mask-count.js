function countRearrangeable(text) {
    const counts = new Map([[0, 1]]);
    let mask = 0;
    let total = 0;
    for (const ch of text) {
        mask ^= 1 << (ch.charCodeAt(0) - 97);
        total += counts.get(mask) || 0;
        for (let bit = 0; bit < 26; bit++) {
            total += counts.get(mask ^ (1 << bit)) || 0;
        }
        counts.set(mask, (counts.get(mask) || 0) + 1);
    }
    return total;
}
