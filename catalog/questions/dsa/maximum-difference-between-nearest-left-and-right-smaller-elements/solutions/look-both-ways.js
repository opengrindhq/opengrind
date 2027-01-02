function maxNearestSmallerDiff(arr) {
    const n = arr.length;
    let best = 0;
    for (let i = 0; i < n; i++) {
        const value = arr[i];
        let l = i - 1;
        while (l >= 0 && arr[l] >= value) l--;
        const leftValue = l >= 0 ? arr[l] : 0;
        let r = i + 1;
        while (r < n && arr[r] >= value) r++;
        const rightValue = r < n ? arr[r] : 0;
        const difference = Math.abs(leftValue - rightValue);
        best = Math.max(best, difference);
    }
    return best;
}
