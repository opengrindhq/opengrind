function countGcdPairs(low, high, g) {
    const lo = Math.floor((low + g - 1) / g); // low / g, rounded up
    const hi = Math.floor(high / g);
    if (lo > hi) return 0;
    // exact[d] counts the pairs (a, b) in [lo, hi] whose gcd is exactly d.
    const exact = new Array(hi + 1).fill(0);
    for (let d = hi; d >= 1; d--) {
        const count = Math.floor(hi / d) - Math.floor((lo - 1) / d); // multiples of d in [lo, hi]
        const shared = count * count;
        let bigger = 0;
        for (let k = 2 * d; k <= hi; k += d) bigger += exact[k];
        exact[d] = shared - bigger;
    }
    return exact[1];
}
