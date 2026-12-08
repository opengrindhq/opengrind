function kIncreasing(arr, k) {
    const n = arr.length;
    let kept = 0;
    for (let start = 0; start < k; start++) {
        const tails = [];  // tails[j] is the smallest last value of a kept run of length j + 1
        for (let i = start; i < n; i += k) {
            // The first run end whose last value is larger than arr[i].
            let lo = 0, hi = tails.length;
            while (lo < hi) {
                const mid = (lo + hi) >> 1;
                if (tails[mid] <= arr[i]) {
                    lo = mid + 1;
                } else {
                    hi = mid;
                }
            }
            tails[lo] = arr[i];
        }
        kept += tails.length;
    }
    return n - kept;
}
