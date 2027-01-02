function kIncreasing(arr, k) {
    const n = arr.length;
    let kept = 0;
    for (let start = 0; start < k; start++) {
        // The positions start, start + k, ... form one chain that must not go down.
        const ends = [];  // ends[m]: the smallest last value of m + 1 kept values
        for (let i = start; i < n; i += k) {
            const x = arr[i];
            const place = firstBigger(ends, x);
            if (place === ends.length) {
                ends.push(x);
            } else {
                ends[place] = x;
            }
        }
        kept += ends.length;
    }
    return n - kept;
}

// The place of the first end bigger than x, or ends.length when none is.
function firstBigger(ends, x) {
    let lo = 0, hi = ends.length;
    while (lo < hi) {
        const mid = (lo + hi) >> 1;
        if (ends[mid] <= x) {
            lo = mid + 1;
        } else {
            hi = mid;
        }
    }
    return lo;
}
