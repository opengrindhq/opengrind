function hasTriplet(arr) {
    const n = arr.length;
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < n; j++) {
            const total = arr[i] + arr[j];
            for (let k = 0; k < n; k++) {
                if (i !== j && i !== k && j !== k && arr[k] === total) return true;
            }
        }
    }
    return false;
}
