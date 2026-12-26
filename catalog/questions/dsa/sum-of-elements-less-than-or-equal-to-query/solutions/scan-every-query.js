function sumAtMost(arr, queries) {
    const out = [];
    for (const q of queries) {
        let total = 0;
        for (const v of arr) {
            if (v <= q) {
                total += v;
            }
        }
        out.push(total);
    }
    return out;
}
