/**
 * @param {number[]} arr1
 * @param {number[]} arr2
 * @return {number}
 */
function makeArrayIncreasing(arr1, arr2) {
    const values = [...new Set(arr2)].sort((a, b) => a - b);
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
            // Smallest value in values that is above last.
            let lo = 0, hi = values.length;
            while (lo < hi) {
                const mid = (lo + hi) >> 1;
                if (values[mid] > last) {
                    hi = mid;
                } else {
                    lo = mid + 1;
                }
            }
            if (lo < values.length) {
                relax(values[lo], ops + 1);
            }
        }
        cheapest = after;
        if (cheapest.size === 0) {
            return -1;
        }
    }
    return Math.min(...cheapest.values());
}
