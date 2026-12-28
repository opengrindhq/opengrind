function countSpecialPrimes(n) {
    if (n < 2) return 0;

    // Strike out every number that a smaller prime divides.
    const prime = new Array(n + 1).fill(true);
    prime[0] = false;
    prime[1] = false;
    for (let i = 2; i * i <= n; i++) {
        if (prime[i]) {
            const start = i * i;
            for (let j = start; j <= n; j += i) prime[j] = false;
        }
    }

    // Mark every sum of a square and a fourth power that fits.
    const marked = new Array(n + 1).fill(false);
    for (let a = 1; a * a + 1 <= n; a++) {
        const square = a * a;
        for (let b = 1; ; b++) {
            const fourth = b ** 4;
            const v = square + fourth;
            if (v > n) break;
            marked[v] = true;
        }
    }

    // Count the numbers that are in both lists.
    let count = 0;
    for (let p = 2; p <= n; p++) {
        if (prime[p] && marked[p]) count++;
    }
    return count;
}
