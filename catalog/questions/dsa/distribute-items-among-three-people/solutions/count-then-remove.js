function countDistributions(n) {
    if (n < 3) return 0;
    const total = (n - 1) * (n - 2) / 2;
    const low = Math.floor(n / 3) + 1;
    const high = Math.floor((n - 1) / 2);
    const ties = Math.max(0, high - low + 1);
    const allEqual = n % 3 === 0 ? 1 : 0;
    return total - 3 * ties - allEqual;
}
