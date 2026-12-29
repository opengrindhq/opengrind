// Moves to the next different order, or returns false after the last one.
function nextOrder(order) {
    let i = order.length - 2;
    while (i >= 0 && order[i] >= order[i + 1]) i--;
    if (i < 0) return false;
    let j = order.length - 1;
    while (order[j] <= order[i]) j--;
    [order[i], order[j]] = [order[j], order[i]];
    for (let a = i + 1, b = order.length - 1; a < b; a++, b--) {
        [order[a], order[b]] = [order[b], order[a]];
    }
    return true;
}

function minPrefixDistinctSum(nums) {
    const order = [...nums].sort((a, b) => a - b);
    let best = Infinity;
    do {
        const seen = new Set();
        let total = 0;
        for (const x of order) {
            seen.add(x);
            total += seen.size;
        }
        best = Math.min(best, total);
    } while (nextOrder(order));
    return best;
}
