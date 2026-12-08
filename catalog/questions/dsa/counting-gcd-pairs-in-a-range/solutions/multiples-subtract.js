function countGcdPairs(low, high, g) {
    const lo = Math.floor((low + g - 1) / g);
    const hi = Math.floor(high / g);
    if (lo > hi) return 0;
    const exact = new Array(hi + 1).fill(0);
    for (let d = hi; d >= 1; d--) {
        const count = Math.floor(hi / d) - Math.floor((lo - 1) / d);
        let pairs = count * count;
        for (let k = 2 * d; k <= hi; k += d) pairs -= exact[k];
        exact[d] = pairs;
    }
    return exact[1];
}
