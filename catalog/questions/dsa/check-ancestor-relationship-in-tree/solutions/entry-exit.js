function isAncestor(parent, xs, ys) {
    const n = parent.length;
    const children = Array.from({length: n}, () => []);
    let root = -1;
    for (let v = 0; v < n; v++) {
        if (parent[v] === -1) root = v;
        else children[parent[v]].push(v);
    }
    const tin = new Array(n).fill(0);
    const tout = new Array(n).fill(0);
    let timer = 0;
    const stack = [[root, false]];
    while (stack.length > 0) {
        const [v, done] = stack.pop();
        if (done) {
            tout[v] = timer;
            continue;
        }
        tin[v] = timer++;
        stack.push([v, true]);
        for (const c of children[v]) stack.push([c, false]);
    }
    return xs.map((x, i) => tin[x] <= tin[ys[i]] && tin[ys[i]] < tout[x]);
}
