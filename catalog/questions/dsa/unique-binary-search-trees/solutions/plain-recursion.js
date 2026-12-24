function numTrees(n) {
    if (n <= 1) {
        return 1;  // an empty side and a single value have one shape each
    }
    let total = 0;
    for (let root = 1; root <= n; root++) {
        const left = root - 1;   // values smaller than the root
        const right = n - root;  // values larger than the root
        const leftWays = numTrees(left);
        const rightWays = numTrees(right);
        const trees = leftWays * rightWays;
        total += trees;
    }
    return total;
}
