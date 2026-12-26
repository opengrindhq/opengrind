function sumAtMost(arr, queries) {
    const values = [...arr].sort((a, b) => a - b);
    const prefix = [0];  // prefix[k] is the sum of the first k sorted values
    for (const v of values) {
        prefix.push(prefix[prefix.length - 1] + v);
    }

    const out = [];
    for (const q of queries) {
        // The first lo values are at most q. Every value from index hi on is greater.
        let lo = 0, hi = values.length;
        while (lo < hi) {
            const mid = Math.floor((lo + hi) / 2);
            if (values[mid] <= q) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        out.push(prefix[lo]);
    }
    return out;
}
