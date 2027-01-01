function countPrimeDigitMultiples(a, b, k) {
    const prime = new Array(91).fill(false);
    for (const p of [2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47, 53, 59, 61, 67, 71, 73, 79, 83, 89]) prime[p] = true;
    const first = Math.floor((a + k - 1) / k) * k; // the first multiple of k at or above a
    let total = 0;
    for (let n = first; n <= b; n += k) {
        let digitSum = 0;
        let rest = n;
        while (rest > 0) {
            digitSum += rest % 10;
            rest = Math.floor(rest / 10);
        }
        if (prime[digitSum]) total++;
    }
    return total;
}
