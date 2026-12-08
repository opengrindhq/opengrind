/**
 * @param {number[]} nums
 * @return {number}
 */
function largestStrongPairXor(nums) {
    const values = Int32Array.from(nums).sort();
    const BITS = 20;
    // A binary trie of the window's values. Node 0 is the root and a link of 0 means no child.
    const capacity = values.length * BITS + 2;
    const zero = new Int32Array(capacity), one = new Int32Array(capacity), count = new Int32Array(capacity);
    let nodes = 1;

    const change = (value, delta) => {
        let node = 0;
        for (let b = BITS - 1; b >= 0; b--) {
            const links = ((value >> b) & 1) === 1 ? one : zero;
            if (links[node] === 0) {
                links[node] = nodes++;
            }
            node = links[node];
            count[node] += delta;
        }
    };

    const largestXorWith = (value) => {
        let node = 0, result = 0;
        for (let b = BITS - 1; b >= 0; b--) {
            const bit = (value >> b) & 1;
            const want = bit === 1 ? zero : one;
            const other = bit === 1 ? one : zero;
            const nxt = want[node];
            if (nxt !== 0 && count[nxt] > 0) {
                result |= 1 << b;
                node = nxt;
            } else {
                node = other[node];
            }
        }
        return result;
    };

    let best = 0, left = 0;
    for (let right = 0; right < values.length; right++) {
        const y = values[right];
        change(y, 1);
        // A value x can pair with y only when 2 * x >= y.
        while (2 * values[left] < y) {
            change(values[left], -1);
            left++;
        }
        best = Math.max(best, largestXorWith(y));
    }
    return best;
}
