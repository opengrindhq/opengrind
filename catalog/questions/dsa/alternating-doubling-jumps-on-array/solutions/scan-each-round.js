function alternatingDoublingJumps(arr, start, x) {
    const a = arr.slice();
    const n = a.length;
    let p = start;
    let goLeft = true;
    while (true) {
        const value = a[p];
        const target = 2 * value;
        let found = -1;
        if (goLeft) {
            for (let k = p - 1; k >= 0; k--) {
                if (a[k] === target) { found = k; break; }
            }
        } else {
            for (let k = p + 1; k < n; k++) {
                if (a[k] === target) { found = k; break; }
            }
        }
        if (found < 0) return a;
        const raised = value + x;
        a[p] = raised;
        p = found;
        goLeft = !goLeft;
    }
}
