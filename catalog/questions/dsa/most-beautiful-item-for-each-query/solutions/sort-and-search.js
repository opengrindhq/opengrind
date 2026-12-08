function maximumBeauty(items, queries) {
    items.sort((a, b) => a[0] - b[0]);
    const n = items.length;
    const prices = items.map(item => item[0]);
    const bestSoFar = [];
    let top = 0;
    for (const item of items) {
        top = Math.max(top, item[1]);
        bestSoFar.push(top);
    }
    return queries.map(budget => {
        let lo = 0, hi = n;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (prices[mid] <= budget) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return lo > 0 ? bestSoFar[lo - 1] : 0;
    });
}
