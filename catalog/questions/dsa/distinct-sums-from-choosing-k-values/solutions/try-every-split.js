function distinctSums(a, b, k) {
    const sums = new Set();
    for (let countA = 0; countA <= k; countA++) {
        const countB = k - countA;
        const total = countA * a + countB * b;
        sums.add(total);
    }
    return [...sums].sort((x, y) => x - y);
}
