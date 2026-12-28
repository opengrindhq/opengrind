function isStable(values, parent) {
    const n = values.length;
    const children = Array.from({length: n}, () => []);
    let root = -1;
    for (let i = 0; i < n; i++) {
        if (parent[i] === -1) root = i;
        else children[parent[i]].push(i);
    }

    // An order that lists every parent before its children.
    const order = [];
    const stack = [root];
    while (stack.length) {
        const v = stack.pop();
        order.push(v);
        for (const c of children[v]) stack.push(c);
    }

    // A subtree is a node and everything below it. Each one starts as the node alone.
    const subtreeSum = values.slice();
    const subtreeCount = new Array(n).fill(1);
    for (let k = n - 1; k >= 0; k--) {
        const u = order[k];
        // The children have already handed up their subtrees. Leave the node itself out.
        const sumBelow = subtreeSum[u] - values[u];
        const countBelow = subtreeCount[u] - 1;
        const scaled = values[u] * countBelow; // compared with the sum, so nothing is divided
        if (countBelow > 0 && scaled <= sumBelow) return "UNSTABLE";
        if (u !== root) {
            subtreeSum[parent[u]] += subtreeSum[u];
            subtreeCount[parent[u]] += subtreeCount[u];
        }
    }
    return "STABLE";
}
