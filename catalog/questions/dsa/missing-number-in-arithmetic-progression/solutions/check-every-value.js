function missingNumber(arr) {
    const n = arr.length;
    const first = arr[0];
    const step = (arr[n - 1] - first) / n; // n values seen plus one missing: n steps from first to last
    for (let i = 0; i < n; i++) {
        const value = arr[i];
        const expected = first + i * step;
        if (value !== expected) {
            return expected;
        }
    }
    return arr[n - 1]; // never reached: the last value always comes after the gap
}
