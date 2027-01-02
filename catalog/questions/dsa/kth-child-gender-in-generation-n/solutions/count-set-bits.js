function kthChildGender(n, k) {
    // The parent of index i is i / 2, rounded down. An odd index is a second child,
    // whose flag is a flip of its parent's. Index 0 is always true.
    // The index can pass 32 bits, and >> keeps only 32, so this halves with Math.floor.
    let index = k - 1;
    let flips = 0;
    while (index > 0) {
        flips += index % 2;
        index = Math.floor(index / 2);
    }
    return flips % 2 === 0;
}
