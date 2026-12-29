function minTime(hens, grains) {
    hens.sort((a, b) => a - b);
    grains.sort((a, b) => a - b);
    const n = grains.length;

    // The first hen alone can walk to the first grain and then on to the last.
    let lo = 0;
    let hi = Math.abs(hens[0] - grains[0]) + grains[n - 1] - grains[0];
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        let g = 0; // how many grains, from the left, are eaten in mid seconds
        for (const h of hens) {
            if (g === n) break;
            const x = grains[g]; // the leftmost uneaten grain
            const near = h - mid, far = h + mid;
            if (x < near) break; // every later hen is even further from it
            if (x > far) continue; // this hen can't help, but a later one may
            let reach;
            if (x >= h) {
                reach = far;
            } else {
                const d = h - x;
                const leftFirst = mid - 2 * d; // seconds left once it is back home
                const rightFirst = Math.floor((mid - d) / 2); // each step out is walked back too
                reach = h + Math.max(leftFirst, rightFirst);
            }
            while (g < n && grains[g] <= reach) g++;
        }
        if (g === n) {
            hi = mid; // more time works too; mid may still be the least
        } else {
            lo = mid + 1; // less time fails too
        }
    }
    return lo;
}
