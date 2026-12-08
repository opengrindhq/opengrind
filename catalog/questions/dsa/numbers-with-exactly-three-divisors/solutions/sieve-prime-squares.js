function numbersWithThreeDivisors(n) {
    let limit = 0;
    while ((limit + 1) * (limit + 1) <= n) limit++;
    const isPrime = new Array(limit + 1).fill(true);
    const result = [];
    for (let p = 2; p <= limit; p++) {
        if (!isPrime[p]) continue;
        result.push(p * p);
        for (let j = p * p; j <= limit; j += p) isPrime[j] = false;
    }
    return result;
}
