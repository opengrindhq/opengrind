function maxNumOfMarkedIndices(nums) {
    const values = [...nums].sort((a, b) => a - b);
    const n = values.length;
    let best = 0;
    for (let pairs = 1; pairs <= Math.floor(n / 2); pairs++) {
        const smalls = values.slice(0, pairs);
        const start = n - pairs;
        const partners = values.slice(start);
        let fitting = 0;
        while (fitting < pairs && 2 * smalls[fitting] <= partners[fitting]) {
            fitting++;
        }
        if (fitting < pairs) break;
        best = pairs;
    }
    return 2 * best;
}
