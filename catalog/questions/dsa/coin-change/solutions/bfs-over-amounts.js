/**
 * @param {number[]} coins
 * @param {number} amount
 * @return {number}
 */
function coinChange(coins, amount) {
    if (amount === 0) {
        return 0;
    }
    const seen = new Array(amount + 1).fill(false);
    seen[amount] = true;
    let level = [amount];
    let used = 0;
    while (level.length > 0) {
        used++;
        const next = [];
        for (const rest of level) {
            for (const coin of coins) {
                const left = rest - coin;
                if (left === 0) {
                    return used;
                }
                if (left > 0 && !seen[left]) {
                    seen[left] = true;
                    next.push(left);
                }
            }
        }
        level = next;
    }
    return -1;
}
