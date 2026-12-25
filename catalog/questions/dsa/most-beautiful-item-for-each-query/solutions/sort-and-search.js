function maximumBeauty(items, queries) {
    items.sort((a, b) => a[0] - b[0]);
    const n = items.length;
    // bestSoFar[i] is the highest beauty among items 0 to i, in price order.
    const bestSoFar = [];
    let top = 0;
    for (let i = 0; i < n; i++) {
        const beauty = items[i][1];
        top = Math.max(top, beauty);
        bestSoFar.push(top);
    }
    const answer = [];
    for (const budget of queries) {
        // Find how many items the budget can buy. The count is always between lo and hi.
        let lo = 0, hi = n;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            const price = items[mid][0];
            if (price <= budget) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        answer.push(lo > 0 ? bestSoFar[lo - 1] : 0);
    }
    return answer;
}
