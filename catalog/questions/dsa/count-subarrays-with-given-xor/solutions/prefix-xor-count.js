/**
 * @param {number[]} arr
 * @param {number} target
 * @return {number}
 */
function countSubarraysWithXor(arr, target) {
    const counts = new Map([[0, 1]]);
    let running = 0, total = 0;
    for (const value of arr) {
        running ^= value;
        total += counts.get(running ^ target) || 0;
        counts.set(running, (counts.get(running) || 0) + 1);
    }
    return total;
}
