function removeIsolatedBits(n) {
    if (n === 0) return 0;
    let isolated = n & ~(n << 1) & ~(n >> 1);
    isolated &= ~1;
    isolated &= ~(1 << (31 - Math.clz32(n)));
    return n & ~isolated;
}
