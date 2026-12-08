function nthTerm(n) {
    if (n % 2 === 1) {
        return 2 ** ((n - 1) / 2);
    }
    let value = 1;
    for (let i = 0; i < n / 2 - 1; i++) {
        value *= 3;
    }
    return value;
}
