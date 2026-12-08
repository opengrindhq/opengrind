/**
 * @param {number[]} amount
 * @return {number}
 */
function fillCups(amount) {
    const total = amount[0] + amount[1] + amount[2];
    const biggest = Math.max(...amount);
    return Math.max(biggest, Math.ceil(total / 2));
}
