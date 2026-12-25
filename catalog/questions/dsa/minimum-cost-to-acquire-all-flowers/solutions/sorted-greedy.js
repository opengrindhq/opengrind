/**
 * @param {number[]} flowers
 * @return {number}
 */
function minCost(flowers) {
    const types = [...flowers].sort((a, b) => a - b);
    let purchases = 0;
    let i = 0;
    while (i < types.length) {
        purchases++;
        const bought = types[i];
        const reach = bought + 4;
        while (i < types.length && types[i] <= reach) i++;
    }
    return purchases;
}
