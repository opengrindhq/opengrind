function largestAfterWindowSort(order, window) {
    const n = order.length;
    let bestStart = 0, bestDrop = -1;
    for (let start = 0; start + window <= n; start++) {
        // The first position sorting this block would lower, or n if the block is already in order.
        let drop = n;
        let smallest = order[start + window - 1];
        for (let i = start + window - 2; i >= start; i--) {
            if (order[i] > smallest) drop = i;
            else smallest = order[i];
        }
        // On a tie the earlier start stays: its block ends sooner.
        if (drop > bestDrop) {
            bestStart = start;
            bestDrop = drop;
        }
    }
    const end = bestStart + window;
    const middle = order.slice(bestStart, end).sort((x, y) => x - y);
    return [...order.slice(0, bestStart), ...middle, ...order.slice(end)];
}
