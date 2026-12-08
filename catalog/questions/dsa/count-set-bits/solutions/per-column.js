function countSetBits(n) {
    let total = 0;
    const big = n + 1;
    for (let p = 1; p <= n; p *= 2) {
        const period = p * 2;
        total += Math.floor(big / period) * p + Math.max(0, big % period - p);
    }
    return total % 1000000007;
}
