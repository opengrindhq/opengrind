function minOperations(values) {
    let g = 0;
    for (const v of values) g = gcd(g, v);
    if (g > 1) return 0;
    const n = values.length;
    const work = [...values];
    let operations = 0;
    for (let i = 0; i < n; i++) {
        while (work[i] % 2 !== 0) {
            const left = Math.min(i, n - 2);  // the last value has no right neighbour
            const a = work[left], b = work[left + 1];
            const difference = a - b, total = a + b;
            work[left] = difference;
            work[left + 1] = total;
            operations++;
        }
    }
    return operations;
}

function gcd(a, b) {
    while (b !== 0) {
        [a, b] = [b, a % b];
    }
    return a;
}
