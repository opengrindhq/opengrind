function flipBits(num, positions) {
    let result = num;
    for (const p of positions) {
        const mask = 1 << (p - 1); // a single 1, at position p
        const flipped = result ^ mask;
        result = flipped;
    }
    return result;
}
