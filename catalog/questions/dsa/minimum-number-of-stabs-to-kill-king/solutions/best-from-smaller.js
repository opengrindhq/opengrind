function minStabs(n) {
    const best = new Array(n + 1).fill(0);  // best[h]: fewest stabs from health h to 0
    for (let h = 1; h <= n; h++) {
        let here = best[h - 1] + 1;
        for (let d = 2; d * d <= h; d++) {  // d is the smaller factor, so h / d is the larger
            if (h % d === 0) {
                const larger = h / d;
                here = Math.min(here, best[larger] + 1);
            }
        }
        best[h] = here;
    }
    return best[n];
}
