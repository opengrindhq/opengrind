function smallestFactorial(n) {
    let m = 1, zeros = 0;
    while (zeros < n) {
        m += 1;
        let rest = m;
        while (rest % 5 === 0) {  // each 5 inside m makes one more zero
            zeros += 1;
            rest /= 5;
        }
    }
    return m;
}
