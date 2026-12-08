function binaryInsertionSort(values) {
    const a = values.slice();
    for (let i = 1; i < a.length; i++) {
        const x = a[i];
        let lo = 0, hi = i;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (a[mid] <= x) lo = mid + 1;
            else hi = mid;
        }
        for (let j = i; j > lo; j--) a[j] = a[j - 1];
        a[lo] = x;
    }
    return a;
}
