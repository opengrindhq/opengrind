/**
 * @param {number[]} pizzas
 * @return {number}
 */
function maxWeight(pizzas) {
    const ranked = [...pizzas].sort((a, b) => b - a);
    const days = ranked.length / 4;
    const oddDays = Math.ceil(days / 2);
    const evenDays = Math.floor(days / 2);
    let total = 0;
    for (let i = 0; i < oddDays; i++) {
        total += ranked[i];
    }
    // Each even day spends one heavier pizza and gains the next one down.
    for (let j = 0; j < evenDays; j++) {
        total += ranked[oddDays + 1 + 2 * j];
    }
    return total;
}
