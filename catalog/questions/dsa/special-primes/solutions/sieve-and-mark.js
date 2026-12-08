function countSpecialPrimes(n) {
    if (n < 2) return 0;
    const prime = new Array(n + 1).fill(true);
    prime[0] = false;
    prime[1] = false;
    for (let i = 2; i * i <= n; i++) {
        if (prime[i]) {
            for (let j = i * i; j <= n; j += i) prime[j] = false;
        }
    }
    const rep = new Array(n + 1).fill(false);
    for (let a = 1; a * a + 1 <= n; a++) {
        for (let b = 1; ; b++) {
            const v = a * a + b ** 4;
            if (v > n) break;
            rep[v] = true;
        }
    }
    let count = 0;
    for (let p = 2; p <= n; p++) {
        if (prime[p] && rep[p]) count++;
    }
    return count;
}
