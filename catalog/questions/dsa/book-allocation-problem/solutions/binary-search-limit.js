function bookAllocation(pages, students) {
    if (students > pages.length) return -1;
    const studentsNeeded = (limit) => {
        let count = 1;
        let load = 0;
        for (const p of pages) {
            const grown = load + p;
            if (grown > limit) {
                count++;
                load = p;
            } else {
                load = grown;
            }
        }
        return count;
    };
    let lo = Math.max(...pages);
    const total = pages.reduce((a, b) => a + b, 0);
    let hi = total;
    while (lo < hi) {
        const mid = lo + Math.floor((hi - lo) / 2);
        const needed = studentsNeeded(mid);
        if (needed <= students) {
            hi = mid;
        } else {
            lo = mid + 1;
        }
    }
    return lo;
}
