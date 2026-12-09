function inorderSuccessor(val, left, right, parent, node) {
    if (right[node] !== -1) {
        let cur = right[node];
        while (left[cur] !== -1) cur = left[cur];
        return cur;
    }
    // Climb while we come up from a right child; the first parent reached from its left child is next.
    let child = node, up = parent[node];
    while (up !== -1 && right[up] === child) {
        child = up;
        up = parent[up];
    }
    return up;
}
