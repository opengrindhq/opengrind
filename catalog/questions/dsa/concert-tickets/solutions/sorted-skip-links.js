/**
 * @param {number[]} prices
 * @param {number[]} budgets
 * @return {number[]}
 */
function assignTickets(prices, budgets) {
    const order = [...prices].sort((a, b) => a - b);
    const n = order.length;
    // Slot k stands for order[k - 1]; slot 0 means no unsold ticket is at or below it.
    const parent = Array.from({length: n + 1}, (_, i) => i);
    const find = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };
    const result = [];
    for (const budget of budgets) {
        let lo = 0, hi = n;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (order[mid] <= budget) lo = mid + 1; else hi = mid;
        }
        const slot = find(lo);
        if (slot === 0) {
            result.push(-1);
        } else {
            result.push(order[slot - 1]);
            parent[slot] = slot - 1;
        }
    }
    return result;
}
