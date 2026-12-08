function sumOrProduct(n, q) {
    if (q === 1) {
        return n * (n + 1) / 2;
    }
    let product = 1;
    for (let k = 2; k <= n; k++) {
        product = product * k % 1000000007;
    }
    return product;
}
