function nonSpecialCount(l, r) {
    let root = Math.floor(Math.sqrt(r));
    while (root * root > r) root--;
    while ((root + 1) * (root + 1) <= r) root++;
    const isPrime = new Array(root + 1).fill(true);
    isPrime[0] = false;
    isPrime[1] = false;
    for (let p = 2; p * p <= root; p++) {
        if (isPrime[p]) {
            for (let m = p * p; m <= root; m += p) {
                isPrime[m] = false;
            }
        }
    }
    let special = 0;
    for (let p = 2; p <= root; p++) {
        if (isPrime[p] && p * p >= l) {
            special++;
        }
    }
    return (r - l + 1) - special;
}
