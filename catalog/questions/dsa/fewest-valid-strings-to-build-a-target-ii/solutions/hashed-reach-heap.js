/**
 * @param {string[]} words
 * @param {string} target
 * @return {number}
 */
function minValidStrings(words, target) {
    const P1 = 1000000007, P2 = 998244353, B1 = 131, B2 = 137;
    // Multiplies two residues below 2^30 exactly, by splitting one of them in halves.
    const mulmod = (a, b, p) => ((a * (b >>> 16)) % p * 65536 + a * (b & 65535)) % p;
    const n = target.length;
    // Hashes of every prefix of the target, under two moduli, and the powers of the base.
    const h1 = new Array(n + 1).fill(0), h2 = new Array(n + 1).fill(0);
    const pw1 = new Array(n + 1).fill(1), pw2 = new Array(n + 1).fill(1);
    for (let i = 0; i < n; i++) {
        const code = target.charCodeAt(i);
        h1[i + 1] = (h1[i] * B1 + code) % P1;
        h2[i + 1] = (h2[i] * B2 + code) % P2;
        pw1[i + 1] = (pw1[i] * B1) % P1;
        pw2[i + 1] = (pw2[i] * B2) % P2;
    }
    // The hash of every prefix of every word, as a text key.
    const known = new Set();
    let longest = 0;
    for (const word of words) {
        longest = Math.max(longest, word.length);
        let a = 0, b = 0;
        for (let t = 0; t < word.length; t++) {
            const code = word.charCodeAt(t);
            a = (a * B1 + code) % P1;
            b = (b * B2 + code) % P2;
            known.add(a + ',' + b);
        }
    }
    // reach[i]: the longest valid piece that starts at position i. Shorter pieces from i are valid too.
    const reach = new Array(n).fill(0);
    for (let i = 0; i < n; i++) {
        let lo = 0, hi = Math.min(longest, n - i);
        while (lo < hi) {
            const mid = (lo + hi + 1) >> 1;
            const stop = i + mid;  // where a piece of mid letters ends
            const a = (h1[stop] - mulmod(h1[i], pw1[mid], P1) + P1) % P1;
            const b = (h2[stop] - mulmod(h2[i], pw2[mid], P2) + P2) % P2;
            if (known.has(a + ',' + b)) {
                lo = mid;
            } else {
                hi = mid - 1;
            }
        }
        reach[i] = lo;
    }
    // A binary min-heap of [pieces, last end covered], ordered by pieces.
    const heap = [];
    const push = (item) => {
        heap.push(item);
        let k = heap.length - 1;
        while (k > 0) {
            const parent = (k - 1) >> 1;
            if (heap[parent][0] <= heap[k][0]) break;
            [heap[parent], heap[k]] = [heap[k], heap[parent]];
            k = parent;
        }
    };
    const pop = () => {
        const last = heap.pop();
        if (heap.length === 0) return;
        heap[0] = last;
        let k = 0;
        for (;;) {
            const left = 2 * k + 1, right = left + 1;
            let smallest = k;
            if (left < heap.length && heap[left][0] < heap[smallest][0]) smallest = left;
            if (right < heap.length && heap[right][0] < heap[smallest][0]) smallest = right;
            if (smallest === k) break;
            [heap[smallest], heap[k]] = [heap[k], heap[smallest]];
            k = smallest;
        }
    };
    // best[j]: fewest pieces that spell target[:j], or -1.
    const best = new Array(n + 1).fill(-1);
    best[0] = 0;
    for (let j = 1; j <= n; j++) {
        const i = j - 1;
        const end = i + reach[i];
        if (best[i] >= 0 && reach[i] > 0) push([best[i], end]);
        while (heap.length > 0 && heap[0][1] < j) pop();
        if (heap.length > 0) best[j] = heap[0][0] + 1;
    }
    return best[n];
}
