function maxPrefixMexSum(arr) {
    const present = new Set(arr);
    let k = 0;
    while (present.has(k)) k++;
    const n = arr.length;
    const climb = k * (k + 1) / 2; // slots 1 to k earn 1, 2, ..., k
    const flat = (n - k) * k; // every later slot earns k
    return climb + flat;
}
