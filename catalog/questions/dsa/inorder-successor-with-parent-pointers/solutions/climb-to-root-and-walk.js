function inorderSuccessor(val, left, right, parent, node) {
    let root = node;
    while (parent[root] !== -1) root = parent[root];
    const stack = [];
    let cur = root, seen = false;
    while (stack.length > 0 || cur !== -1) {
        // Go as far left as possible, keeping the nodes passed on the way for later.
        while (cur !== -1) {
            stack.push(cur);
            cur = left[cur];
        }
        const visited = stack.pop();
        if (seen) return visited; // the first node visited after the given one
        seen = visited === node;
        cur = right[visited];
    }
    return -1;
}
