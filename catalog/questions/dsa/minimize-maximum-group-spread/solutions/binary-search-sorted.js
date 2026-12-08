function minMaxSpread(photos, k) {
    const a = [...photos].sort((x, y) => x - y);
    const n = a.length;
    const feasible = (limit) => {
        const ok = new Array(n + 1).fill(0);
        const prefix = new Array(n + 2).fill(0);
        ok[0] = 1;
        prefix[1] = 1;
        let lo = 0;
        for (let i = 1; i <= n; i++) {
            if (i >= k) {
                while (a[i - 1] - a[lo] > limit) lo++;
                if (lo <= i - k && prefix[i - k + 1] - prefix[lo] > 0) ok[i] = 1;
            }
            prefix[i + 1] = prefix[i] + ok[i];
        }
        return ok[n] === 1;
    };
    let low = 0, high = a[n - 1] - a[0];
    while (low < high) {
        const mid = Math.floor((low + high) / 2);
        if (feasible(mid)) high = mid;
        else low = mid + 1;
    }
    return low;
}
