function minPrefixLength(r, unit, arr) {
    if (arr.length === 0) return -1;
    const target = r * unit;
    let total = 0;
    for (let i = 0; i < arr.length; i++) {
        total += arr[i];
        if (total >= target) return i + 1;
    }
    return 0;
}
