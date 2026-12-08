function hasTriplet(arr) {
    const values = new Set(arr);
    const n = arr.length;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            if (values.has(arr[i] + arr[j])) return true;
        }
    }
    return false;
}
