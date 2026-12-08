function canConvertWithin(a, b, k) {
    let mismatches = 0;
    for (let i = 0; i < a.length; i++) {
        if (a[i] !== b[i]) mismatches++;
    }
    return mismatches <= k;
}
