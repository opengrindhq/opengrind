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
        // The first entry at or above x. pos is the length when there is none.
        const pos = lowerBound(ordered, x);
        let clear = true;
        // Only the entry on each side of x can be the nearest one.
        if (pos < ordered.length) {
            const gapAbove = ordered[pos] - x;
            if (gapAbove <= d) clear = false;
        }
        if (pos > 0) {
            const gapBelow = x - ordered[pos - 1];
            if (gapBelow <= d) clear = false;
        }
        if (clear) count++;
    }
    return count;
}
