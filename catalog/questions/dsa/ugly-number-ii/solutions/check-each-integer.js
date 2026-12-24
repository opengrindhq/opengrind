function nthUglyNumber(n) {
    let count = 0;
    let x = 0;
    while (count < n) {
        x++;
        let rest = x;
        for (const factor of [2, 3, 5]) {
            while (rest % factor === 0) {
                rest /= factor;
            }
        }
        if (rest === 1) count++;
    }
    return x;
}
