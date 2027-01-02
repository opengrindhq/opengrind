function hasTriplet(arr) {
    const values = new Set(arr);
    const n = arr.length;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            const total = arr[i] + arr[j];
            if (values.has(total)) return true;
        }
    }
    return false;
}
