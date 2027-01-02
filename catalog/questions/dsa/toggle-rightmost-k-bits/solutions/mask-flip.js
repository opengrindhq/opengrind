function toggleRightmostBits(n, k) {
    const mask = 2 ** k - 1; // a 1 in each of the rightmost k positions
    return n ^ mask; // a 1 in mask toggles the bit of n, a 0 keeps it
}
