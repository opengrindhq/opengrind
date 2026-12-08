function bitOperations(n, i) {
    const mask = 1 << i;
    let count = 0;
    for (let x = n; x !== 0; x &= x - 1) count++;
    return [(n & mask) !== 0 ? 1 : 0, n | mask, n & ~mask, n ^ mask, count];
}
