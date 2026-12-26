/**
 * @param {number[]} arr
 * @return {number}
 */
function minSetSize(arr) {
    const half = arr.length / 2;
    const freq = new Map();
    for (const value of arr) freq.set(value, (freq.get(value) || 0) + 1);
    // buckets[c] is how many values appear exactly c times.
    const buckets = new Array(arr.length + 1).fill(0);
    for (const count of freq.values()) buckets[count]++;
    let removed = 0, chosen = 0;
    for (let count = arr.length; count >= 1; count--) {
        for (let t = 0; t < buckets[count]; t++) {
            if (removed >= half) return chosen;
            removed += count;
            chosen++;
        }
    }
    return chosen;
}
