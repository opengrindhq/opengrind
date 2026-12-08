/**
 * @param {number[]} happiness
 * @return {number}
 */
function minUnhappiness(happiness) {
    const values = [...happiness].sort((a, b) => a - b);
    let total = 0;
    for (let i = 0; i < values.length; i++) {
        total += Math.abs(values[i] - (i + 1));
    }
    return total;
}
