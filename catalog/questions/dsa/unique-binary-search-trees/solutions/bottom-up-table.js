function numTrees(n) {
    const ways = new Array(n + 1).fill(0);
    ways[0] = 1;
    for (let size = 1; size <= n; size++) {
        for (let left = 0; left < size; left++) {
            ways[size] += ways[left] * ways[size - 1 - left];
        }
    }
    return ways[n];
}
