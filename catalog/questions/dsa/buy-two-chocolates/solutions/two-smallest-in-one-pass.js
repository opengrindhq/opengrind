/**
 * @param {number[]} prices
 * @param {number} money
 * @return {number}
 */
function buyChoco(prices, money) {
    let first = Infinity, second = Infinity;
    for (const p of prices) {
        if (p < first) {
            second = first;
            first = p;
        } else if (p < second) {
            second = p;
        }
    }
    const cost = first + second;
    return cost <= money ? money - cost : money;
}
