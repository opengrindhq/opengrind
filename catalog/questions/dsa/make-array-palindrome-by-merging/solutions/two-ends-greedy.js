function minMerges(arr) {
    const a = arr.slice();
    let i = 0, j = a.length - 1, ops = 0;
    while (i < j) {
        const first = a[i], last = a[j];
        if (first === last) {
            i++;
            j--;
        } else if (first < last) {
            a[i + 1] += first;
            i++;
            ops++;
        } else {
            a[j - 1] += last;
            j--;
            ops++;
        }
    }
    return ops;
}
