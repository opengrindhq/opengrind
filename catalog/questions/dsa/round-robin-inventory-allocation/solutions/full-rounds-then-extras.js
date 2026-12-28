/**
 * @param {number[]} customer_ids
 * @param {number[]} quantities
 * @param {number[]} bids
 * @param {number[]} times
 * @param {number} inventory
 * @return {number[]}
 */
function unservedCustomers(customer_ids, quantities, bids, times, inventory) {
    const n = customer_ids.length;
    const unitsNeeded = (k) => quantities.reduce((sum, q) => sum + Math.min(q, k), 0);
    let lo = 0;
    let hi = quantities.reduce((m, q) => Math.max(m, q), 0);
    while (lo < hi) {
        const mid = Math.floor((lo + hi + 1) / 2);
        const needed = unitsNeeded(mid);
        if (needed <= inventory) lo = mid;
        else hi = mid - 1;
    }
    const got = quantities.map((q) => Math.min(q, lo));
    let left = inventory - unitsNeeded(lo);
    const order = customer_ids.map((_, i) => i);
    order.sort((a, b) => (bids[a] !== bids[b] ? bids[b] - bids[a] : times[a] - times[b]));
    for (const i of order) {
        if (left === 0) break;
        if (quantities[i] > lo) {
            got[i]++;
            left--;
        }
    }
    const result = [];
    for (let i = 0; i < n; i++) if (got[i] === 0) result.push(customer_ids[i]);
    return result.sort((a, b) => a - b);
}
