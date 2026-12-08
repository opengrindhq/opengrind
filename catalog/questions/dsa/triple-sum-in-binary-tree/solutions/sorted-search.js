function hasTripleSum(root, x) {
    const values = [];
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        if (node === null || node === undefined) continue;
        values.push(node.val);
        stack.push(node.left, node.right);
    }
    values.sort((a, b) => a - b);
    const n = values.length;
    for (let i = 0; i + 2 < n; i++) {
        let lo = i + 1, hi = n - 1;
        const target = x - values[i];
        while (lo < hi) {
            const s = values[lo] + values[hi];
            if (s === target) return true;
            if (s < target) lo++;
            else hi--;
        }
    }
    return false;
}
