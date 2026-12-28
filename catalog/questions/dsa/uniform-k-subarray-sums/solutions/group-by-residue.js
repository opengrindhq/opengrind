function minReplacements(arr, k) {
    let kept = 0;
    for (let r = 0; r < k; r++) {
        const counts = new Map();
        let common = arr[r];
        for (let i = r; i < arr.length; i += k) {
            const x = arr[i];
            counts.set(x, (counts.get(x) || 0) + 1);
            if (counts.get(x) > counts.get(common)) common = x;
        }
        const best = counts.get(common);
        kept += best;
    }
    return arr.length - kept;
}
