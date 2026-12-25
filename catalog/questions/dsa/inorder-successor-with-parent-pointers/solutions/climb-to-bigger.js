function inorderSuccessor(val, left, right, parent, node) {
    if (right[node] !== -1) {
        // Right once, then left to the end: each node reached is smaller than the last.
        let cur = right[node], best = node;
        while (cur !== -1) {
            best = cur;
            cur = left[cur];
        }
        return best;
    }
    // Nothing below on the right: climb to the first bigger value.
    let up = parent[node];
    while (up !== -1 && val[up] < val[node]) up = parent[up];
    return up;
}
