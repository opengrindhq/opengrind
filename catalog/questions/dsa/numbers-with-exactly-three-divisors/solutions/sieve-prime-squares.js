function numbersWithThreeDivisors(n) {
    // The largest number whose square still fits in n.
    let limit = 0;
    while ((limit + 1) * (limit + 1) <= n) limit++;
    const isPrime = new Array(limit + 1).fill(true);
    const result = [];
    for (let p = 2; p <= limit; p++) {
        if (!isPrime[p]) continue;
        const square = p * p;
        result.push(square);
        // Smaller multiples of p have a smaller prime factor, so they are struck out already.
        for (let j = square; j <= limit; j += p) isPrime[j] = false;
    }
    return result;
}
