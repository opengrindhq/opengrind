function flipBits(num, positions) {
    let result = num;
    for (const p of positions) result ^= 1 << (p - 1);
    return result;
}
