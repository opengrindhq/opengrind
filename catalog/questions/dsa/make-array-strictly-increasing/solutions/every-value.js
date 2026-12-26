/**
 * @param {number[]} arr1
 * @param {number[]} arr2
 * @return {number}
 */
function makeArrayIncreasing(arr1, arr2) {
    // cheapest.get(last) is the fewest changes so far, when the array ends with the value last.
    let cheapest = new Map([[-1, 0]]);
    for (const x of arr1) {
        const after = new Map();
        const relax = (value, ops) => {
            if (!after.has(value) || ops < after.get(value)) {
                after.set(value, ops);
            }
        };
        for (const [last, ops] of cheapest) {
            if (x > last) {
                relax(x, ops);
            }
            for (const value of arr2) {
                if (value > last) {
                    relax(value, ops + 1);
                }
            }
        }
        cheapest = after;
        if (cheapest.size === 0) {
            return -1;
        }
    }
    return Math.min(...cheapest.values());
}
