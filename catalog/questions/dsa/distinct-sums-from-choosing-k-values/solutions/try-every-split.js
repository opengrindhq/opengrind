function distinctSums(a, b, k) {
    const sums = new Set();
    for (let i = 0; i <= k; i++) {
        sums.add(i * a + (k - i) * b);
    }
    return [...sums].sort((x, y) => x - y);
}
