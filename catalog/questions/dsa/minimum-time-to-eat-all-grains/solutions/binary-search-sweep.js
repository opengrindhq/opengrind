function minTime(hens, grains) {
    hens.sort((a, b) => a - b);
    grains.sort((a, b) => a - b);
    const canFinish = (t) => {
        let g = 0;
        for (const h of hens) {
            if (g === grains.length) break;
            const x = grains[g];
            if (x < h - t) return false;
            let reach;
            if (x >= h) {
                if (x - h > t) continue;
                reach = h + t;
            } else {
                const d = h - x;
                reach = h + Math.max(t - 2 * d, Math.floor((t - d) / 2));
            }
            while (g < grains.length && grains[g] <= reach) g++;
        }
        return g === grains.length;
    };
    let lo = 0, hi = 2000000000;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        if (canFinish(mid)) hi = mid; else lo = mid + 1;
    }
    return lo;
}
