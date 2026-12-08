/**
 * @param {number} capacity
 * @param {number} threshold
 * @param {number[]} demands
 * @return {number[]}
 */
function bagRefill(capacity, threshold, demands) {
    let current = capacity;
    const result = [];
    for (const demand of demands) {
        if (demand > current) {
            result.push(-1);
            continue;
        }
        current -= demand;
        if (current < threshold) {
            current = capacity;
        }
        result.push(current);
    }
    return result;
}
