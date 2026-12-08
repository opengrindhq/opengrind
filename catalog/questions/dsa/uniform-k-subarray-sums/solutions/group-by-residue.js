function minReplacements(arr, k) {
    let kept = 0;
    for (let r = 0; r < k; r++) {
        const counts = new Map();
        let best = 0;
        for (let i = r; i < arr.length; i += k) {
            const c = (counts.get(arr[i]) || 0) + 1;
            counts.set(arr[i], c);
            best = Math.max(best, c);
        }
        kept += best;
    }
    return arr.length - kept;
}
