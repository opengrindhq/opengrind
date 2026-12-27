/**
 * @param {number} num
 * @return {number}
 */
function maxDiff(num) {
    const s = String(num);
    let high = num, low = num;
    for (const x of s) {
        // Keeping x as it is gives num, so these start there.
        let smallest = num, largest = num;
        for (const y of '0123456789') {
            const result = s.split(x).join(y);
            // A result that starts with 0 is not allowed.
            if (result[0] === '0') continue;
            const value = Number(result);
            smallest = Math.min(smallest, value);
            largest = Math.max(largest, value);
        }
        low = Math.min(low, smallest);
        high = Math.max(high, largest);
    }
    return high - low;
}
