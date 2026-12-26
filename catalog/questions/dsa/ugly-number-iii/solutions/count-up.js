function nthUglyNumber(n, a, b, c) {
    let x = 0, found = 0;
    while (true) {
        x++;
        const rest_a = x % a, rest_b = x % b, rest_c = x % c;
        if (rest_a === 0 || rest_b === 0 || rest_c === 0) {
            found++;  // at least one of the three divides x
        }
        if (found === n) {
            return x;
        }
    }
}
