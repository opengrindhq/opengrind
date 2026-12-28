function subarrayMedians(arr, starts, ends) {
    const values = [...new Set(arr)].sort((x, y) => x - y);
    const rank = new Map();
    values.forEach((v, i) => rank.set(v, i));
    const top = values.length - 1;
    // Node 0 is the empty tree: it is its own left and right child.
    const left = [0];
    const right = [0];
    const count = [0];

    // Each value makes new nodes for the ranges that hold it, and links to old nodes for the rest.
    const roots = [0];
    for (const v of arr) {
        const pos = rank.get(v);
        let old = roots[roots.length - 1], low = 0, high = top;
        roots.push(count.length);
        while (true) {
            const node = count.length;
            left.push(left[old]);
            right.push(right[old]);
            count.push(count[old] + 1);
            if (low === high) {
                break;
            }
            const middle = Math.floor((low + high) / 2);
            if (pos <= middle) {
                left[node] = count.length; // the node the next pass makes
                old = left[old];
                high = middle;
            } else {
                right[node] = count.length;
                old = right[old];
                low = middle + 1;
            }
        }
    }

    const answers = [];
    for (let q = 0; q < starts.length; q++) {
        let before = roots[starts[q] - 1];
        let upto = roots[ends[q]];
        const length = ends[q] - starts[q] + 1;
        let k = Math.floor((length + 1) / 2);
        let lo = 0, hi = top;
        while (lo < hi) {
            const mid = Math.floor((lo + hi) / 2);
            const uptoEnd = count[left[upto]];
            const beforeStart = count[left[before]];
            const inLeft = uptoEnd - beforeStart;
            if (k <= inLeft) {
                before = left[before];
                upto = left[upto];
                hi = mid;
            } else {
                k -= inLeft;
                before = right[before];
                upto = right[upto];
                lo = mid + 1;
            }
        }
        answers.push(values[lo]);
    }
    return answers;
}
