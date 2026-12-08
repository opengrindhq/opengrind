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
        let lo = 0, hi = primes.length - 1, best = -1;
        while (lo <= hi) {
            const mid = (lo + hi) >> 1;
            if (primes[mid] < target) {
                best = mid;
                lo = mid + 1;
            } else {
                hi = mid - 1;
            }
        }
        if (best >= 0) {
            x -= primes[best];
        }
        if (x <= prev) return false;
        prev = x;
    }
    return true;
}
