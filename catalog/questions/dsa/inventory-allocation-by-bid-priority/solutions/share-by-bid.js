function allocateUnfilled(bids, requests, stock) {
    const n = bids.length;
    const order = [...Array(n).keys()].sort((a, b) => bids[b] - bids[a]);
    const unfilled = [];
    let start = 0;
    while (start < n) {
        let end = start;
        while (end < n && bids[order[end]] === bids[order[start]]) end++;
        const group = order.slice(start, end).sort((a, b) => a - b);
        let demand = 0, maxReq = 0;
        for (const i of group) {
            demand += requests[i];
            maxReq = Math.max(maxReq, requests[i]);
        }
        if (stock >= demand) {
            stock -= demand;
        } else {
            const unitsFor = (rounds) => group.reduce((s, i) => s + Math.min(requests[i], rounds), 0);
            // Find the most full rounds the stock can pay for.
            let lo = 0, hi = maxReq;
            while (lo < hi) {
                const mid = Math.floor((lo + hi + 1) / 2);
                const needed = unitsFor(mid);
                if (needed <= stock) lo = mid; else hi = mid - 1;
            }
            const rounds = lo;
            // The next round can't finish: its units go to the first customers still waiting.
            let extra = stock - unitsFor(rounds);
            for (const i of group) {
                let got = Math.min(requests[i], rounds);
                if (requests[i] > rounds && extra > 0) {
                    got++;
                    extra--;
                }
                if (got < requests[i]) unfilled.push(i);
            }
            stock = 0;
        }
        start = end;
    }
    return unfilled.sort((a, b) => a - b);
}
