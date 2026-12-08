function bookAllocation(pages, students) {
    if (students > pages.length) return -1;
    const studentsNeeded = (limit) => {
        let count = 1;
        let load = 0;
        for (const p of pages) {
            if (load + p > limit) {
                count++;
                load = p;
            } else {
                load += p;
            }
        }
        return count;
    };
    let lo = Math.max(...pages);
    let hi = pages.reduce((a, b) => a + b, 0);
    while (lo < hi) {
        const mid = lo + Math.floor((hi - lo) / 2);
        if (studentsNeeded(mid) <= students) {
            hi = mid;
        } else {
            lo = mid + 1;
        }
    }
    return lo;
}
