function findExtrema(arr) {
    const n = arr.length;
    const minima = [];
    const maxima = [];
    for (let i = 0; i < n; i++) {
        let lowerThanAll = true, higherThanAll = true;
        for (const j of [i - 1, i + 1]) {
            if (j < 0 || j >= n) continue;
            if (arr[i] >= arr[j]) lowerThanAll = false;
            if (arr[i] <= arr[j]) higherThanAll = false;
        }
        if (lowerThanAll) minima.push(i);
        if (higherThanAll) maxima.push(i);
    }
    if (minima.length === 0) minima.push(-1);
    if (maxima.length === 0) maxima.push(-1);
    return [minima, maxima];
}
