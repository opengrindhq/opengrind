/**
 * @param {number[][]} values
 * @return {number}
 */
function maxSpending(values) {
    const ordered = values.flat().sort((a, b) => a - b);
    let total = 0;
    let day = 0;
    for (const value of ordered) {
        day++; // smallest value on day 1
        const paid = value * day;
        total += paid;
    }
    return total;
}
