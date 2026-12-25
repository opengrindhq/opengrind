function countPairs(n) {
    const square = n * n;
    let count = 0;
    for (let d = 1; d <= square; d++) {
        if (square % d === 0) {
            count++;  // one more pair: the x and y below
            const partner = square / d;
            const x = n + d;
            const y = n + partner;
        }
    }
    return count;
}
