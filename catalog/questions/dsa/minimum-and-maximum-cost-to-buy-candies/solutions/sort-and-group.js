function minMaxCandyCost(costs, k) {
    const a = [...costs].sort((x, y) => x - y);
    const n = a.length;
    let least = 0;
    let lo = 0, hi = n - 1;
    while (lo <= hi) {
        least += a[lo];
        lo++;
        hi -= k;
    }
    let most = 0;
    lo = 0;
    hi = n - 1;
    while (lo <= hi) {
        most += a[hi];
        hi--;
        lo += k;
    }
    return [least, most];
}
