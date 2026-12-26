function factorial(n) {
    if (n === 0) {
        return 1;
    }
    const smaller = n - 1;
    const rest = factorial(smaller);
    const product = n * rest;
    return product;
}
