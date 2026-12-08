/**
 * @param {number[]} arr
 * @return {number}
 */
function minSetSize(arr) {
    const half = arr.length / 2;
    const freq = new Map();
    for (const x of arr) freq.set(x, (freq.get(x) || 0) + 1);
    // buckets[c] counts the values that appear exactly c times.
    const buckets = new Array(arr.length + 1).fill(0);
    for (const c of freq.values()) buckets[c]++;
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
