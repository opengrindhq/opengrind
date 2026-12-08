function countDistinctLcmQuotients(a) {
    if (a === 0) return 1;
    let count = 0;
    for (let d = 1; d * d <= a; d++) {
        if (a % d === 0) count += d * d === a ? 1 : 2;
    }
    return count;
}
