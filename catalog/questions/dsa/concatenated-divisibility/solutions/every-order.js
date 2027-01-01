/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number[]}
 */
function concatenatedDivisibility(nums, k) {
    // Sorted first, nextOrder goes from the smallest order to the largest, so the first hit is the answer.
    const order = [...nums].sort((a, b) => a - b);
    do {
        let rem = 0;
        for (const x of order) {
            rem = (rem * 10 ** String(x).length + x) % k;
        }
        if (rem === 0) return order;
    } while (nextOrder(order));
    return [];
}

// Turns the order into the next larger one. Returns false when there is none.
function nextOrder(order) {
    let i = order.length - 2;
    while (i >= 0 && order[i] >= order[i + 1]) i--;
    if (i < 0) return false;
    let j = order.length - 1;
    while (order[j] <= order[i]) j--;
    [order[i], order[j]] = [order[j], order[i]];
    for (let a = i + 1, b = order.length - 1; a < b; a++, b--) [order[a], order[b]] = [order[b], order[a]];
    return true;
}
