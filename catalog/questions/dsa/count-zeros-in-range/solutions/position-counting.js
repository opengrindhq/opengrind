function countZeros(n) {
    let total = 0;
    for (let p = 1; p <= n; p *= 10) {
        const high = Math.floor(n / (p * 10));
        const cur = Math.floor(n / p) % 10;
        const low = n % p;
        if (high > 0) {
            const full = (high - 1) * p;
            const last = cur === 0 ? low + 1 : p;
            total += full + last;
        }
    }
    return total;
}
