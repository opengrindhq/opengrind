function minDays(points, k) {
    const us = points.map(([x, y]) => x + y);
    const vs = points.map(([x, y]) => x - y);
    const reachable = (days) => {
        for (const pu of us) {
            for (const qv of vs) {
                const lowU = pu - days, lowV = qv - days;
                for (const [du, dv] of [[0, 0], [1, 0], [0, 1]]) {
                    const cu = lowU + du, cv = lowV + dv;
                    if ((cu - cv) % 2 !== 0) continue;
                    const x = (cu + cv) / 2, y = (cu - cv) / 2;
                    let count = 0;
                    for (const [a, b] of points) {
                        if (Math.abs(x - a) + Math.abs(y - b) <= days) count++;
                    }
                    if (count >= k) return true;
                }
            }
        }
        return false;
    };
    let lo = 0, hi = 80000;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        if (reachable(mid)) hi = mid;
        else lo = mid + 1;
    }
    return lo;
}
