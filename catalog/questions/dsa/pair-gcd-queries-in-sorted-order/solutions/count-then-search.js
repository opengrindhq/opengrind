function gcdValues(nums, queries) {
    let top = 0;
    for (const x of nums) top = Math.max(top, x);
    const count = new Array(top + 1).fill(0);
    for (const x of nums) count[x]++;
    const exact = new Array(top + 1).fill(0);
    for (let g = top; g >= 1; g--) {
        let together = 0;
        for (let m = g; m <= top; m += g) together += count[m];
        exact[g] = (together * (together - 1)) / 2;
        for (let m = 2 * g; m <= top; m += g) exact[g] -= exact[m];
    }
    const running = new Array(top + 1).fill(0);
    for (let g = 1; g <= top; g++) running[g] = running[g - 1] + exact[g];
    return queries.map((q) => {
        let lo = 0, hi = top;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (running[mid] > q) hi = mid; else lo = mid + 1;
        }
        return lo;
    });
}
