function largestAfterWindowSort(order, window) {
    let best = null;
    for (let start = 0; start + window <= order.length; start++) {
        const candidate = order.slice();
        const middle = candidate.slice(start, start + window).sort((x, y) => x - y);
        for (let i = 0; i < window; i++) candidate[start + i] = middle[i];
        if (best === null || lexGreater(candidate, best)) best = candidate;
    }
    return best;
}

function lexGreater(a, b) {
    for (let i = 0; i < a.length; i++) {
        if (a[i] !== b[i]) return a[i] > b[i];
    }
    return false;
}
