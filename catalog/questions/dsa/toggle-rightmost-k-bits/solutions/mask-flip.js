function toggleRightmostBits(n, k) {
    const mask = 2 ** k - 1;
    return n ^ mask;
}
