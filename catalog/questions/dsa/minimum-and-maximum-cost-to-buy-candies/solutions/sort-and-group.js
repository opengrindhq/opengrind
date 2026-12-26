function minMaxCandyCost(costs, k) {
    const a = [...costs].sort((x, y) => x - y);
    const n = a.length;
    let least = 0;
    let lo = 0, hi = n - 1;
    while (lo <= hi) {
        const paid = a[lo];
        least += paid;
        lo++;
        hi -= k;
    }
    let most = 0;
    lo = 0;
    hi = n - 1;
    while (lo <= hi) {
        const paid = a[hi];
        most += paid;
        hi--;
        lo += k;
    }
    return [least, most];
}
