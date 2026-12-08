function countPairs(n) {
    let count = 1;
    let m = n;
    for (let p = 2; p * p <= m; p++) {
        if (m % p === 0) {
            let e = 0;
            while (m % p === 0) {
                m /= p;
                e++;
            }
            count *= 2 * e + 1;
        }
    }
    if (m > 1) {
        count *= 3;
    }
    return count;
}
