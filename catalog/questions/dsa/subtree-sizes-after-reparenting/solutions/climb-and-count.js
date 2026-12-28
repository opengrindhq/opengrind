function findSubtreeSizes(parent, s) {
    const n = parent.length;
    // Find each node's new parent by climbing its original ancestors.
    const newParent = new Array(n).fill(-1);
    for (let x = 1; x < n; x++) {
        let y = parent[x];
        while (y !== -1 && s[y] !== s[x]) y = parent[y];
        newParent[x] = y !== -1 ? y : parent[x];
    }

    // Every node adds one to itself and to each of its final ancestors.
    const size = new Array(n).fill(0);
    for (let v = 0; v < n; v++) {
        let u = v;
        while (u !== -1) {
            size[u]++;
            u = newParent[u];
        }
    }
    return size;
}
