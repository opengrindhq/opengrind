function allocateUnfilled(bids, requests, stock) {
    const n = bids.length;
    // Highest bid first. The sort is stable, so equal bids stay in index order.
    const order = [...Array(n).keys()].sort((a, b) => bids[b] - bids[a]);
    const got = new Array(n).fill(0);
    let start = 0;
    while (start < n) {
        const bid = bids[order[start]];
        let waiting = [];  // the customers with this bid who still want a unit
        let end = start;
        while (end < n && bids[order[end]] === bid) {
            if (requests[order[end]] > 0) waiting.push(order[end]);
            end++;
        }
        let rounds = 0;
        while (waiting.length > 0 && stock > 0) {
            rounds++;
            const still = [];
            for (const i of waiting) {
                if (stock > 0) {
                    got[i]++;
                    stock--;
                }
                if (got[i] < requests[i]) still.push(i);
            }
            waiting = still;
        }
        start = end;
    }
    const unfilled = [];
    for (let i = 0; i < n; i++) {
        if (got[i] < requests[i]) unfilled.push(i);
    }
    return unfilled;
}
