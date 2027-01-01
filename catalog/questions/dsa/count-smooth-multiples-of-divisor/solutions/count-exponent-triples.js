function countSmoothMultiples(n, d) {
    const primes = [2, 3, 5];
    const counts = [0, 0, 0];
    for (let i = 0; i < 3; i++) {
        while (d % primes[i] === 0) {
            d /= primes[i];
            counts[i]++;
        }
    }
    if (d !== 1) return 0;
    const power = (base, e) => {
        let r = 1;
        for (let i = 0; i < e; i++) r *= base;
        return r;
    };
    let total = 0;
    for (let p2 = power(2, counts[0]); p2 <= n; p2 *= 2) {
        for (let p3 = p2 * power(3, counts[1]); p3 <= n; p3 *= 3) {
            for (let p5 = p3 * power(5, counts[2]); p5 <= n; p5 *= 5) {
                total++;
            }
        }
    }
    return total;
}
