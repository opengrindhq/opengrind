function consecutiveNumbersSum(n) {
    // Try every starting number, adding consecutive numbers until the sum reaches n.
    let count = 0;
    for (let start = 1; start <= n; start++) {
        let total = 0, term = start;
        while (total < n) {
            total += term;
            term++;
        }
        if (total === n) count++;
    }
    return count;
}
