/**
 * @param {number[]} arr
 * @return {number}
 */
function minSetSize(arr) {
    const half = arr.length / 2;
    const freq = new Map();
    for (const value of arr) freq.set(value, (freq.get(value) || 0) + 1);
    const counts = [...freq.values()].sort((a, b) => b - a);
    let removed = 0, chosen = 0;
    for (const count of counts) {
        if (removed >= half) break;
        removed += count;
        chosen++;
    }
    return chosen;
}
