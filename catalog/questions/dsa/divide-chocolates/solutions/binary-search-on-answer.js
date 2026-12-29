function divideChocolates(arr, k) {
    const countPieces = (target) => {
        let pieces = 0, run = 0;
        for (const x of arr) {
            const grown = run + x;
            if (grown >= target) {
                pieces++;
                run = 0;
            } else {
                run = grown;
            }
        }
        return pieces;
    };
    const need = k + 1;
    let lo = arr[0], hi = 0;
    for (const x of arr) {
        lo = Math.min(lo, x);
        hi += x;
    }
    while (lo < hi) {
        const mid = lo + Math.floor((hi - lo + 1) / 2);
        const made = countPieces(mid);
        if (made >= need) lo = mid;
        else hi = mid - 1;
    }
    return lo;
}
