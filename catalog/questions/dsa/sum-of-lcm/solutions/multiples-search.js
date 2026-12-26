function sumOfLcm(n) {
    let total = 0;
    for (let i = 1; i <= n; i++) {
        // Try n, 2n, 3n and so on until i divides one of them.
        let k = 1;
        while ((k * n) % i !== 0) k++;
        const multiple = k * n;
        total += multiple;
    }
    return total;
}
