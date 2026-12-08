function leastGreaterElement(arr) {
    const seen = [];
    const result = new Array(arr.length).fill(-1);
    for (let i = arr.length - 1; i >= 0; i--) {
        let lo = 0, hi = seen.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (seen[mid] <= arr[i]) lo = mid + 1; else hi = mid;
        }
        if (lo < seen.length) result[i] = seen[lo];
        seen.splice(lo, 0, arr[i]);
    }
    return result;
}
