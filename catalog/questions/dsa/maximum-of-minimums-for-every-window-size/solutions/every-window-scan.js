function maxOfMins(arr) {
    const n = arr.length;
    const NONE = -Infinity;
    const best = new Array(n + 1).fill(NONE);
    for (let start = 0; start < n; start++) {
        let low = arr[start];
        for (let end = start; end < n; end++) {
            low = Math.min(low, arr[end]);
            const size = end - start + 1;
            if (low > best[size]) best[size] = low;
        }
    }
    return best.slice(1);
}
