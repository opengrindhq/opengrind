function isStable(values, parent) {
    const n = values.length;
    const children = Array.from({length: n}, () => []);
    let root = -1;
    for (let i = 0; i < n; i++) {
        if (parent[i] === -1) root = i;
        else children[parent[i]].push(i);
    }
    const order = [];
    const stack = [root];
    while (stack.length) {
        const u = stack.pop();
        order.push(u);
        for (const c of children[u]) stack.push(c);
    }
    const subSum = values.slice();
    const subCnt = new Array(n).fill(1);
    for (let k = n - 1; k >= 0; k--) {
        const u = order[k];
        const dCnt = subCnt[u] - 1;
        const dSum = subSum[u] - values[u];
        if (dCnt > 0 && values[u] * dCnt <= dSum) return "UNSTABLE";
        if (parent[u] !== -1) {
            subSum[parent[u]] += subSum[u];
            subCnt[parent[u]] += subCnt[u];
        }
    }
    return "STABLE";
}
