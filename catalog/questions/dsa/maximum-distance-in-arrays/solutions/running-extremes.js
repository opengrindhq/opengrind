function maxDistance(arrays) {
    let best = 0;
    let low = arrays[0][0];
    let high = arrays[0][arrays[0].length - 1];
    for (let i = 1; i < arrays.length; i++) {
        const arr = arrays[i];
        const last = arr[arr.length - 1];
        best = Math.max(best, last - low, high - arr[0]);
        low = Math.min(low, arr[0]);
        high = Math.max(high, last);
    }
    return best;
}
