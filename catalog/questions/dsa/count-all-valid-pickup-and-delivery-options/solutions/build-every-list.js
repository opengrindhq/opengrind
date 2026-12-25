/**
 * @param {number} n
 * @return {number}
 */
function countOrders(n) {
    const MOD = 1000000007;
    let lists = [[]];
    for (let i = 1; i <= n; i++) {
        const events = 2 * i;
        const longer = [];
        for (const old of lists) {
            for (let pickup = 0; pickup < events - 1; pickup++) {
                for (let delivery = pickup + 1; delivery < events; delivery++) {
                    // The pair takes these two places; the old events fill the rest in their old order.
                    const made = old.slice();
                    made.splice(pickup, 0, "P" + i);
                    made.splice(delivery, 0, "D" + i);
                    longer.push(made);
                }
            }
        }
        lists = longer;
    }
    return lists.length % MOD;
}
