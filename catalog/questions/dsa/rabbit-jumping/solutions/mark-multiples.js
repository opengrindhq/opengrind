function remainingCarrots(n, factors) {
    const eaten = new Array(n + 1).fill(false);
    const distinct = new Set(factors);
    for (const a of distinct) {
        for (let m = a; m <= n; m += a) {
            eaten[m] = true;
        }
    }
    let left = 0;
    for (let x = 1; x <= n; x++) {
        if (!eaten[x]) left++;
    }
    return left;
}
