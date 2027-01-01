function countDistinctLcmQuotients(a) {
    if (a === 0) return 1;
    let count = 0;
    for (let d = 1; d <= a; d++) {
        const remainder = a % d;
        if (remainder === 0) count++;
    }
    return count;
}
