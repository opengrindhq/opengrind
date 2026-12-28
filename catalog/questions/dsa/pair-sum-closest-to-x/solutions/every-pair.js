function closestPairSum(arr, x) {
    const n = arr.length;
    let best = null;
    let bestGap = Infinity;
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            const total = arr[i] + arr[j];
            const gap = Math.abs(total - x);
            if (gap < bestGap) {
                bestGap = gap;
                best = [arr[i], arr[j]];
            }
        }
    }
    return best;
}
