/**
 * @param {number[]} arr
 * @param {number} target
 * @return {number}
 */
function countSubarraysWithXor(arr, target) {
    const counts = new Map([[0, 1]]); // how many times each running XOR came up; the empty start counts once
    let running = 0, total = 0;
    for (const value of arr) {
        running ^= value;
        const need = running ^ target; // the running XOR just before a subarray that ends here and gives target
        const found = counts.get(need) || 0;
        total += found;
        counts.set(running, (counts.get(running) || 0) + 1);
    }
    return total;
}
