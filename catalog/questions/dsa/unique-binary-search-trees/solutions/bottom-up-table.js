function numTrees(n) {
    const ways = new Array(n + 1).fill(0);
    ways[0] = 1;  // an empty side has one shape
    for (let size = 1; size <= n; size++) {
        for (let root = 1; root <= size; root++) {
            const left = root - 1;      // values smaller than the root
            const right = size - root;  // values larger than the root
            const trees = ways[left] * ways[right];
            ways[size] += trees;
        }
    }
    return ways[n];
}
