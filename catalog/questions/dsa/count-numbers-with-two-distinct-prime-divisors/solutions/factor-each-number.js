function countTwoPrimeDivisors(n) {
    let answer = 0;
    for (let k = 2; k <= n; k++) {
        const primes = [];
        let rest = k;
        for (let p = 2; p * p <= rest; p++) {
            if (rest % p === 0) {
                primes.push(p);
                while (rest % p === 0) rest /= p;
            }
        }
        // No smaller prime divides what is left, so it is prime too.
        if (rest > 1) primes.push(rest);
        if (primes.length === 2) answer++;
    }
    return answer;
}
