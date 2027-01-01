/**
 * @param {number} capacity
 * @param {number} threshold
 * @param {number[]} demands
 * @return {number[]}
 */
function bagRefill(capacity, threshold, demands) {
    const result = [];
    for (let i = 0; i < demands.length; i++) {
        let current = capacity;
        let output = 0;
        for (let j = 0; j <= i; j++) {
            const demand = demands[j];
            if (demand > current) {
                output = -1;
                continue;
            }
            const left = current - demand;
            current = left;
            if (left < threshold) {
                current = capacity;
            }
            output = current;
        }
        result.push(output);
    }
    return result;
}
