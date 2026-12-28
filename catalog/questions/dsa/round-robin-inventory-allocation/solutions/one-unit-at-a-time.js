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
    // Highest bid first; equal bids go by the earlier time.
    const order = customer_ids.map((_, c) => c);
    order.sort((a, b) => (bids[a] !== bids[b] ? bids[b] - bids[a] : times[a] - times[b]));
    const got = new Array(n).fill(0);
    let left = inventory;
    let gave = true;
    // Keep going round until the stock is gone or nobody wants more.
    while (left > 0 && gave) {
        gave = false;
        for (const i of order) {
            if (left === 0) break;
            if (got[i] < quantities[i]) {
                got[i]++;
                left--;
                gave = true;
            }
        }
    }
    return customer_ids.filter((_, c) => got[c] === 0).sort((a, b) => a - b);
}
