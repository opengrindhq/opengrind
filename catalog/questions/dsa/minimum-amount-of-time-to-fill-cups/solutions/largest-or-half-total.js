/**
 * @param {number[]} amount
 * @return {number}
 */
function fillCups(amount) {
    const total = amount[0] + amount[1] + amount[2];
    const biggest = Math.max(...amount);
    const half = Math.ceil(total / 2);
    const seconds = Math.max(biggest, half);
    return seconds;
}
