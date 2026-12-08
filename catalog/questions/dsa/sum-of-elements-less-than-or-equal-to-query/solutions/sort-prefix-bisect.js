function sumAtMost(arr, queries) {
    const values = [...arr].sort((a, b) => a - b);
    const prefix = [0];
    for (const v of values) {
        prefix.push(prefix[prefix.length - 1] + v);
    }
    return queries.map(q => {
        let lo = 0, hi = values.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (values[mid] <= q) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return prefix[lo];
    });
}
