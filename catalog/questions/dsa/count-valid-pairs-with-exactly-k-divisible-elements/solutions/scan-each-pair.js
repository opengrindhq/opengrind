function countValidPairs(arr, k, x) {
    let total = 0;
    const n = arr.length;
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            const lo = arr[i], hi = arr[j];
            if (lo <= hi) {
                let inside = 0;
                for (const v of arr) {
                    if (lo <= v && v <= hi && v % x === 0) inside++;
                }
                if (inside === k) total++;
            }
        }
    }
    return total;
}
