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
    let best = 0;
    for (let target = lo; target <= hi; target++) {
        const made = countPieces(target);
        if (made < need) break;
        best = target;
    }
    return best;
}
