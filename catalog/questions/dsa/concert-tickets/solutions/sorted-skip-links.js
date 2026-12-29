/**
 * @param {number[]} prices
 * @param {number[]} budgets
 * @return {number[]}
 */
function assignTickets(prices, budgets) {
    const order = [...prices].sort((a, b) => a - b);
    const n = order.length;
    // Slot k stands for order[k - 1]; slot 0 means no unsold ticket is left.
    // An unsold slot points to itself, a sold one to a slot before it.
    const parent = Array.from({length: n + 1}, (_, i) => i);
    const lastWithin = (budget) => {
        let lo = 0, hi = n;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (order[mid] <= budget) lo = mid + 1; else hi = mid;
        }
        return lo;
    };
    const result = [];
    for (const budget of budgets) {
        const reach = lastWithin(budget);  // the last slot within budget
        let slot = reach;
        while (parent[slot] !== slot) {
            const at = slot;
            const link = parent[at];
            parent[at] = parent[link];  // skip a slot, so the next walk is shorter
            slot = parent[at];
        }
        let paid = -1;
        if (slot > 0) {
            paid = order[slot - 1];
            parent[slot] = slot - 1;
        }
        result.push(paid);
    }
    return result;
}
