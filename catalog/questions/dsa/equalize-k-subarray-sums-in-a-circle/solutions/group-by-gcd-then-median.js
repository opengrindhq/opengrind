function makeSubKSumEqual(arr, k) {
    const n = arr.length;
    // Equal window sums force arr[i] == arr[(i + k) % n], so each class of indices mod gcd(n, k) holds one value.
    let a = n, b = k;
    while (b !== 0) {
        [a, b] = [b, a % b];
    }
    const groups = a;
    let total = 0;
    for (let start = 0; start < groups; start++) {
        const values = [];
        for (let i = start; i < n; i += groups) {
            values.push(arr[i]);
        }
        values.sort((x, y) => x - y);
        const middle = values[Math.floor(values.length / 2)];
        let cost = 0;
        for (const v of values) {
            const gap = Math.abs(v - middle);
            cost += gap;
        }
        total += cost;
    }
    return total;
}
