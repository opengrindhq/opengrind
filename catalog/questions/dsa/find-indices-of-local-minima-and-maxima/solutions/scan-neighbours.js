function findExtrema(arr) {
    const n = arr.length;
    const minima = [];
    const maxima = [];
    for (let i = 0; i < n; i++) {
        let lower = true, higher = true;
        for (const j of [i - 1, i + 1]) {
            if (j < 0 || j >= n) continue;
            if (arr[i] >= arr[j]) lower = false;
            if (arr[i] <= arr[j]) higher = false;
        }
        if (lower) minima.push(i);
        if (higher) maxima.push(i);
    }
    if (minima.length === 0) minima.push(-1);
    if (maxima.length === 0) maxima.push(-1);
    return [minima, maxima];
}
