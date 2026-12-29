function closestToTarget(arr, target) {
    let best = Math.abs(arr[0] - target);
    for (let end = 0; end < arr.length; end++) {
        let value = arr[end];
        for (let start = end; start >= 0; start--) {
            value &= arr[start];  // the AND of the range from start to end
            const gap = Math.abs(value - target);
            best = Math.min(best, gap);
        }
    }
    return best;
}
