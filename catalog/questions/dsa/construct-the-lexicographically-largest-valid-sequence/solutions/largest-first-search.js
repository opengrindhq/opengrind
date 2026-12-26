/**
 * @param {number} n
 * @return {number[]}
 */
function constructDistancedSequence(n) {
    const size = 2 * n - 1;
    const seq = new Array(size).fill(0);
    const used = new Array(n + 1).fill(false);

    // Fill from pos onward; true once every position is filled.
    const place = (pos) => {
        if (pos === size) return true;
        if (seq[pos] !== 0) return place(pos + 1);
        for (let v = n; v >= 1; v--) {
            if (used[v]) continue;
            if (v === 1) {
                seq[pos] = 1;
                used[1] = true;
                if (place(pos + 1)) return true;
                seq[pos] = 0;
                used[1] = false;
            } else {
                const second = pos + v;
                if (second < size && seq[second] === 0) {
                    seq[pos] = v;
                    seq[second] = v;
                    used[v] = true;
                    if (place(pos + 1)) return true;
                    seq[pos] = 0;
                    seq[second] = 0;
                    used[v] = false;
                }
            }
        }
        return false;
    };

    place(0);
    return seq;
}
