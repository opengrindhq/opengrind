/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function getLengthOfOptimalCompression(s, k) {
    const n = s.length;

    const encoded = (t) => {
        let size = 0, i = 0;
        while (i < t.length) {
            let j = i;
            while (j < t.length && t[j] === t[i]) j++;
            size += j - i === 1 ? 1 : 1 + String(j - i).length;
            i = j;
        }
        return size;
    };

    // Moves drop on to the next set of positions of the same size. False when there is none.
    const advance = (drop) => {
        const size = drop.length;
        let p = size - 1;
        while (p >= 0 && drop[p] === n - size + p) p--;
        if (p < 0) return false;
        drop[p]++;
        for (let q = p + 1; q < size; q++) drop[q] = drop[q - 1] + 1;
        return true;
    };

    let best = encoded(s);
    for (let removed = 1; removed <= Math.min(k, n); removed++) {
        // drop holds the positions to delete, in increasing order.
        const drop = Array.from({length: removed}, (_, p) => p);
        do {
            let t = "";
            let next = 0;
            for (let idx = 0; idx < n; idx++) {
                if (next < removed && drop[next] === idx) next++;
                else t += s[idx];
            }
            const length = encoded(t);
            best = Math.min(best, length);
        } while (advance(drop));
    }
    return best;
}
