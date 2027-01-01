function alternatingDoublingJumps(arr, start, x) {
    const a = arr.slice();
    const n = a.length;
    let p = start;
    let goLeft = true;
    while (true) {
        const value = a[p];
        const target = 2 * value;
        const matches = [];
        for (let k = 0; k < n; k++) {
            const onSide = goLeft ? k < p : k > p;
            if (onSide && a[k] === target) matches.push(k);
        }
        if (matches.length === 0) return a;
        // Matches are in index order, so the nearest is last on the left and first on the right.
        const found = goLeft ? matches[matches.length - 1] : matches[0];
        const raised = value + x;
        a[p] = raised;
        p = found;
        goLeft = !goLeft;
    }
}
