function countSuitableSweets(sweet, expiry, queries) {
    const n = sweet.length;
    const expirySorted = [...expiry].sort((a, b) => a - b);
    const lowerBound = (v) => {
        let lo = 0, hi = n;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (expirySorted[mid] < v) lo = mid + 1; else hi = mid;
        }
        return lo;
    };
    const upperBound = (v) => {
        let lo = 0, hi = n;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (expirySorted[mid] <= v) lo = mid + 1; else hi = mid;
        }
        return lo;
    };
    const bySweet = [...Array(n).keys()].sort((a, b) => sweet[b] - sweet[a]);
    const queryOrder = [...queries.keys()].sort((a, b) => queries[b][0] - queries[a][0]);
    const tree = new Array(n + 1).fill(0);
    const answers = new Array(queries.length).fill(0);
    let added = 0, p = 0;
    for (const j of queryOrder) {
        const x = queries[j][0], y = queries[j][1];
        while (p < n && sweet[bySweet[p]] >= x) {
            for (let i = lowerBound(expiry[bySweet[p]]) + 1; i <= n; i += i & -i) tree[i]++;
            added++;
            p++;
        }
        const upTo = upperBound(y);
        let atOrBelow = 0;
        for (let i = upTo; i > 0; i -= i & -i) atOrBelow += tree[i];
        answers[j] = added - atOrBelow;
    }
    return answers;
}
