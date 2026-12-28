function findSubarray(arr) {
    const n = arr.length;
    let lo = 0, lowest = arr[0];   // earlier index with the smallest value minus index
    let hi = 0, highest = arr[0];  // earlier index with the largest value plus index
    for (let j = 1; j < n; j++) {
        const minus = arr[j] - j;
        const plus = arr[j] + j;
        // arr[j] - arr[lo] > j - lo + 1 says the same as rise >= 2
        const rise = minus - lowest;
        const fall = highest - plus;
        if (rise >= 2) return [lo + 1, j + 1];
        if (fall >= 2) return [hi + 1, j + 1];
        if (minus < lowest) { lo = j; lowest = minus; }
        if (plus > highest) { hi = j; highest = plus; }
    }
    return [-1, -1];
}
