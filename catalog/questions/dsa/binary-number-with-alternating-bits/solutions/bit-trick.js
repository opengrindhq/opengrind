function hasAlternatingBits(n) {
    const shifted = n >> 1;    // every bit now sits under its right neighbour
    const x = n ^ shifted;     // 1 where a bit differs from its left neighbour; the first bit always gives 1
    const above = x + 1;       // if x is all ones, the carry clears every one of them
    const shared = x & above;  // 0 only when x is all ones
    return shared === 0;
}
