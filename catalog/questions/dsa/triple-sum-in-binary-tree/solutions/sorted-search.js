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
        let low = i + 1, high = n - 1;
        const target = x - values[i];
        while (low < high) {
            const pair = values[low] + values[high];
            if (pair === target) return true;
            if (pair < target) low++;
            else high--;
        }
    }
    return false;
}
