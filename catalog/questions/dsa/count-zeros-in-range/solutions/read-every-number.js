function countZeros(n) {
    let total = 0;
    for (let x = 1; x <= n; x++) {
        let rest = x;
        while (rest > 0) {
            if (rest % 10 === 0) {
                total += 1;
            }
            rest = Math.floor(rest / 10);
        }
    }
    return total;
}
