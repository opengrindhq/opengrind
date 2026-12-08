/**
 * @param {number} slots
 * @param {number[]} payments
 * @param {number[][]} requests
 * @return {number}
 */
function maxProfit(slots, payments, requests) {
    const owner = new Array(slots).fill(-1);
    const place = (company, tried) => {
        for (const slot of requests[company]) {
            if (tried[slot]) continue;
            tried[slot] = true;
            if (owner[slot] === -1 || place(owner[slot], tried)) {
                owner[slot] = company;
                return true;
            }
        }
        return false;
    };
    const order = payments.map((_, i) => i).sort((a, b) => payments[b] - payments[a]);
    let total = 0;
    for (const company of order) {
        if (place(company, new Array(slots).fill(false))) {
            total += payments[company];
        }
    }
    return total;
}
