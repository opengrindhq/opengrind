/**
 * @param {number[]} nums
 * @param {number} k
 * @param {number} multiplier
 * @return {number[]}
 */
function getFinalState(nums, k, multiplier) {
    const MOD = 1000000007n;
    const n = nums.length;
    if (multiplier === 1) return nums.map((v) => v % 1000000007);

    const vals = nums.slice();
    const biggest = Math.max(...vals);

    // A binary min-heap of [value, index] pairs, ordered by value and then by index.
    const heap = [];
    const less = (a, b) => a[0] < b[0] || (a[0] === b[0] && a[1] < b[1]);
    const siftDown = (start) => {
        let i = start;
        for (;;) {
            let s = i;
            const l = 2 * i + 1, r = l + 1;
            if (l < heap.length && less(heap[l], heap[s])) s = l;
            if (r < heap.length && less(heap[r], heap[s])) s = r;
            if (s === i) return;
            [heap[i], heap[s]] = [heap[s], heap[i]];
            i = s;
        }
    };
    for (let i = 0; i < n; i++) heap.push([vals[i], i]);
    for (let i = Math.floor(n / 2) - 1; i >= 0; i--) siftDown(i);

    // Multiply the smallest while the result stays at most the largest. Values never pass the largest this way.
    let done = 0;
    while (done < k) {
        const [v, i] = heap[0];
        const grown = v * multiplier;
        if (grown > biggest) break;
        heap[0] = [grown, i];
        siftDown(0);
        vals[i] = grown;
        done++;
    }

    // Now the smallest times the multiplier beats every number, so the rest run in rounds. Each round
    // multiplies every number once, in the order of (value, index) seen here.
    const rest = k - done;
    const rounds = Math.floor(rest / n);
    const extra = rest % n;
    const order = [...Array(n).keys()].sort((a, b) => vals[a] - vals[b] || a - b);
    const times = new Array(n).fill(rounds);
    for (let t = 0; t < extra; t++) times[order[t]]++;

    const powMod = (base, exp) => {
        let result = 1n;
        let b = BigInt(base) % MOD;
        let e = exp;
        while (e > 0) {
            if (e % 2 === 1) result = (result * b) % MOD;
            b = (b * b) % MOD;
            e = Math.floor(e / 2);
        }
        return result;
    };
    return vals.map((v, i) => Number((BigInt(v) % MOD) * powMod(multiplier, times[i]) % MOD));
}
