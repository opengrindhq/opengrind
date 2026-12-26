function primeSubOperation(nums) {
    const max = 1000;
    const isPrime = new Array(max + 1).fill(true);
    isPrime[0] = isPrime[1] = false;
    for (let i = 2; i * i <= max; i++) {
        if (isPrime[i]) {
            for (let j = i * i; j <= max; j += i) {
                isPrime[j] = false;
            }
        }
    }
    const primes = [];
    for (let i = 2; i <= max; i++) {
        if (isPrime[i]) primes.push(i);
    }

    let prev = 0;
    for (let x of nums) {
        const target = x - prev;
        let chosen = 0;
        for (let k = primes.length - 1; k >= 0; k--) {
            if (primes[k] < target) {
                chosen = primes[k];
                break;
            }
        }
        x -= chosen;
        if (x <= prev) return false;
        prev = x;
    }
    return true;
}
