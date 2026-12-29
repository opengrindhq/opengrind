/**
 * @param {number[]} happiness
 * @return {number}
 */
function minUnhappiness(happiness) {
    const values = [...happiness].sort((a, b) => a - b);
    let total = 0;
    for (let i = 0; i < values.length; i++) {
        const slot = i + 1;
        const gap = Math.abs(values[i] - slot);
        total += gap;
    }
    return total;
}
