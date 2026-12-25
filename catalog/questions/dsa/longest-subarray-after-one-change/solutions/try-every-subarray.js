// Can the subarray arr[lo..hi] become strictly increasing by changing only position k?
function fits(arr, lo, hi, k) {
    let prev = null;
    for (let p = lo; p <= hi; p++) {
        if (p === k) continue;
        if (prev !== null && arr[p] <= prev) return false;
        prev = arr[p];
    }
    if (lo < k && k < hi) {
        // An integer must fit strictly between the two neighbours.
        const gap = arr[k + 1] - arr[k - 1];
        if (gap < 2) return false;
    }
    return true;
}

/**
 * @param {number[]} arr
 * @return {number}
 */
function longestAfterOneChange(arr) {
    const n = arr.length;
    let best = 1;
    for (let lo = 0; lo < n; lo++) {
        for (let hi = lo; hi < n; hi++) {
            if (hi - lo + 1 <= best) continue;
            for (let k = lo; k <= hi; k++) {
                if (fits(arr, lo, hi, k)) {
                    best = hi - lo + 1;
                    break;
                }
            }
        }
    }
    return best;
}
