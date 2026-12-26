function nthPrime(n) {
    let count = 0;
    let k = 1;
    while (count < n) {
        k++;
        let isPrime = true;
        let d = 2;
        while (d * d <= k) {
            if (k % d === 0) {
                isPrime = false;
                break;
            }
            d++;
        }
        if (isPrime) count++;
    }
    return k;
}
