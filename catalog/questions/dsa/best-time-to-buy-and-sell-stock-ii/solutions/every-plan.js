/**
 * @param {number[]} prices
 * @return {number}
 */
function maxProfit(prices) {
    // The most money the days from `day` on can add, given whether we hold a share.
    function best(day, holding) {
        if (day === prices.length) return 0; // an unsold share is worth nothing now
        const price = prices[day];
        let move = "wait";
        const waited = best(day + 1, holding);
        let after, moved;
        if (holding) {
            move = "sell";
            after = best(day + 1, false);
            moved = after + price;
        } else {
            move = "buy";
            after = best(day + 1, true);
            moved = after - price;
        }
        const answer = Math.max(waited, moved);
        return answer;
    }

    const total = best(0, false);
    return total;
}
