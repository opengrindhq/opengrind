/**
 * @param {number[]} pizzas
 * @return {number}
 */
function maxWeight(pizzas) {
    const ranked = [...pizzas].sort((a, b) => b - a);
    const days = Math.floor(ranked.length / 4);
    const oddDays = Math.floor((days + 1) / 2);
    let top = 0; // the heaviest pizza not yet used
    let total = 0;
    // Plan all the odd days, then all the even days.
    for (let day = 0; day < days; day++) {
        if (day >= oddDays) {
            top++; // an even day spends one pizza above its gain
        }
        const gain = ranked[top];
        top++;
        total += gain;
    }
    return total;
}
