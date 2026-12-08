function lowerBound(values, target) {
    let lo = 0, hi = values.length;
    while (lo < hi) {
        const mid = (lo + hi) >> 1;
        if (values[mid] < target) lo = mid + 1;
        else hi = mid;
    }
    return lo;
}

function findTheDistanceValue(arr1, arr2, d) {
    const ordered = [...arr2].sort((a, b) => a - b);
    let count = 0;
    for (const x of arr1) {
        const pos = lowerBound(ordered, x);
        let clear = true;
        // The two entries around the insertion point are the only candidates for being close.
        if (pos < ordered.length && ordered[pos] - x <= d) clear = false;
        if (pos > 0 && x - ordered[pos - 1] <= d) clear = false;
        if (clear) count++;
    }
    return count;
}
