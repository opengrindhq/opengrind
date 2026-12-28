/**
 * @param {number[]} customer_ids
 * @param {number[]} quantities
 * @param {number[]} bids
 * @param {number[]} times
 * @param {number} inventory
 * @return {number[]}
 */
function unservedCustomers(customer_ids, quantities, bids, times, inventory) {
    // Highest bid first; equal bids go by the earlier time.
    const order = customer_ids.map((_, c) => c);
    order.sort((a, b) => (bids[a] !== bids[b] ? bids[b] - bids[a] : times[a] - times[b]));
    let left = inventory;
    const unserved = [];
    // Nobody gives a unit back, so whoever gets one in the first round is served for good.
    for (const i of order) {
        if (quantities[i] > 0 && left > 0) left--;
        else unserved.push(customer_ids[i]);
    }
    return unserved.sort((a, b) => a - b);
}
