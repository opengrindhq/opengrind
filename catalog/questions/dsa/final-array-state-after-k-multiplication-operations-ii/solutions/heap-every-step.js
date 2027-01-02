/**
 * @param {number[]} nums
 * @param {number} k
 * @param {number} multiplier
 * @return {number[]}
 */
function getFinalState(nums, k, multiplier) {
    const MOD = 1000000007n;
    const n = nums.length;
    const factor = BigInt(multiplier);
    const vals = nums.map((v) => BigInt(v)); // full-size values soon pass what a plain number holds exactly

    // A binary min-heap of [value, index] pairs, ordered by value and then by index.
    const heap = vals.map((v, i) => [v, i]);
    const less = (a, b) => a[0] < b[0] || (a[0] === b[0] && a[1] < b[1]);
    const siftDown = (start) => {
        let i = start;
        for (;;) {
            let s = i;
            const l = 2 * i + 1, r = l + 1;
            if (l < n && less(heap[l], heap[s])) s = l;
            if (r < n && less(heap[r], heap[s])) s = r;
            if (s === i) return;
            [heap[i], heap[s]] = [heap[s], heap[i]];
            i = s;
        }
    };
    for (let i = Math.floor(n / 2) - 1; i >= 0; i--) siftDown(i);

    for (let step = 1; step <= k; step++) {
        const [v, i] = heap[0];
        const grown = v * factor; // kept at full size, so the next comparison is right
        vals[i] = grown;
        heap[0] = [grown, i];
        siftDown(0);
    }
    return vals.map((v) => Number(v % MOD));
}
