function countSmoothMultiples(n, d) {
    let total = 0;
    for (let multiple = d; multiple <= n; multiple += d) {
        let rest = multiple;
        for (const p of [2, 3, 5]) {
            while (rest % p === 0) rest /= p;
        }
        if (rest === 1) total++;
    }
    return total;
}
