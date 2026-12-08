function maxPrefixMexSum(arr) {
    const present = new Set(arr);
    let k = 0;
    while (present.has(k)) k++;
    const n = arr.length;
    return k * (k + 1) / 2 + (n - k) * k;
}
