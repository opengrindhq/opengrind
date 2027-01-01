function isAncestor(parent, xs, ys) {
    const result = [];
    for (let i = 0; i < xs.length; i++) {
        const x = xs[i], y = ys[i];
        let v = y;
        let found = false;
        while (v !== -1) {
            if (v === x) {
                found = true;
                break;
            }
            v = parent[v];
        }
        result.push(found);
    }
    return result;
}
