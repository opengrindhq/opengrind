function subarrayMedians(arr, starts, ends) {
    const values = [...new Set(arr)].sort((x, y) => x - y);
    const top = values.length - 1;
    const left = [0];
    const right = [0];
    const count = [0];
    function insert(prev, lo, hi, pos) {
        const node = count.length;
        const l = left[prev];
        const r = right[prev];
        left.push(l);
        right.push(r);
        count.push(count[prev] + 1);
        if (lo < hi) {
            const mid = Math.floor((lo + hi) / 2);
            if (pos <= mid) {
                left[node] = insert(l, lo, mid, pos);
            } else {
                right[node] = insert(r, mid + 1, hi, pos);
            }
        }
        return node;
    }
    const rank = new Map();
    values.forEach((v, i) => rank.set(v, i));
    const roots = [0];
    for (const v of arr) {
        roots.push(insert(roots[roots.length - 1], 0, top, rank.get(v)));
    }
    const answers = [];
    for (let q = 0; q < starts.length; q++) {
        let a = roots[starts[q] - 1];
        let b = roots[ends[q]];
        const len = ends[q] - starts[q] + 1;
        const k0 = Math.floor((len + 1) / 2);
        let k = k0;
        let lo = 0, hi = top;
        while (lo < hi) {
            const mid = Math.floor((lo + hi) / 2);
            const inLeft = count[left[b]] - count[left[a]];
            if (k <= inLeft) {
                a = left[a];
                b = left[b];
                hi = mid;
            } else {
                k -= inLeft;
                a = right[a];
                b = right[b];
                lo = mid + 1;
            }
        }
        answers.push(values[lo]);
    }
    return answers;
}
