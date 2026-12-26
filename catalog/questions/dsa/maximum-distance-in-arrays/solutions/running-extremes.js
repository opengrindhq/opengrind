function maxDistance(arrays) {
    let best = 0;
    let low = arrays[0][0];
    let high = arrays[0][arrays[0].length - 1];
    for (let i = 1; i < arrays.length; i++) {
        // Each list is sorted, so its first value is its smallest and its last value is its largest.
        const first = arrays[i][0];
        const last = arrays[i][arrays[i].length - 1];
        const up = last - low;
        const down = high - first;
        best = Math.max(best, up, down);
        // Update only after measuring, so this list is never paired with itself.
        low = Math.min(low, first);
        high = Math.max(high, last);
    }
    return best;
}
