function kCenters(dist, k) {
    const n = dist.length;
    let best = Infinity;
    for (let mask = 1; mask < (1 << n); mask++) {
        let bits = 0;
        for (let m = mask; m > 0; m >>= 1) bits += m & 1;
        if (bits !== k) continue;
        let worst = 0;
        for (let city = 0; city < n; city++) {
            let nearest = Infinity;
            for (let s = 0; s < n; s++) {
                if ((mask >> s) & 1) nearest = Math.min(nearest, dist[city][s]);
            }
            worst = Math.max(worst, nearest);
        }
        best = Math.min(best, worst);
    }
    return best;
}
