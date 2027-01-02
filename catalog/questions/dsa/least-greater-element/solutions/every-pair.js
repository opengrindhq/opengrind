function leastGreaterElement(arr) {
    const n = arr.length;
    const result = new Array(n).fill(-1);
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            const later = arr[j];
            if (later > arr[i] && (result[i] === -1 || later < result[i])) {
                result[i] = later;
            }
        }
    }
    return result;
}
