function allocateUnfilled(bids, requests, stock) {
    const n = bids.length;
    const order = [...Array(n).keys()].sort((a, b) => bids[b] - bids[a]);
    const unfilled = [];
    let pos = 0;
    while (pos < n) {
        let end = pos;
        while (end < n && bids[order[end]] === bids[order[pos]]) end++;
        const group = order.slice(pos, end).sort((a, b) => a - b);
        let demand = 0, maxReq = 0;
        for (const i of group) {
            demand += requests[i];
            maxReq = Math.max(maxReq, requests[i]);
        }
        if (stock >= demand) {
            stock -= demand;
        } else {
            const total = (t) => group.reduce((s, i) => s + Math.min(requests[i], t), 0);
            let lo = 0, hi = maxReq;
            while (lo < hi) {
                const mid = Math.floor((lo + hi + 1) / 2);
                if (total(mid) <= stock) lo = mid; else hi = mid - 1;
            }
            let extra = stock - total(lo);
            for (const i of group) {
                let got = Math.min(requests[i], lo);
                if (requests[i] > lo && extra > 0) {
                    got++;
                    extra--;
                }
                if (got < requests[i]) unfilled.push(i);
            }
            stock = 0;
        }
        pos = end;
    }
    return unfilled.sort((a, b) => a - b);
}
