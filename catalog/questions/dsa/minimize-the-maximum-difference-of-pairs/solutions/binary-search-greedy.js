/**
 * @param {number[]} nums
 * @param {number} p
 * @return {number}
 */
function minimizeMax(nums, p) {
    const values = [...nums].sort((a, b) => a - b);
    let low = 0, high = values[values.length - 1] - values[0];
    while (low < high) {
        const middle = Math.floor((low + high) / 2);
        let pairs = 0;
        let i = 0;
        while (i + 1 < values.length) {
            if (values[i + 1] - values[i] <= middle) {
                pairs++;
                i += 2;
            } else {
                i++;
            }
        }
        if (pairs >= p) {
            high = middle;
        } else {
            low = middle + 1;
        }
    }
    return low;
}
