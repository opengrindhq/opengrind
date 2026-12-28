function findSubarray(arr) {
    const n = arr.length;
    for (let l = 0; l < n; l++) {
        let mx = arr[l], mn = arr[l];
        for (let r = l; r < n; r++) {
            mx = Math.max(mx, arr[r]);
            mn = Math.min(mn, arr[r]);
            const gap = mx - mn;
            const length = r - l + 1;
            if (gap > length) return [l + 1, r + 1];
        }
    }
    return [-1, -1];
}
