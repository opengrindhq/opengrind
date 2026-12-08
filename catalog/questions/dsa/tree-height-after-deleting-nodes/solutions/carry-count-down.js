function heightAfterDeletions(parent, deleted) {
    const n = parent.length;
    const gone = new Array(n).fill(false);
    for (const v of deleted) gone[v] = true;
    const children = Array.from({length: n}, () => []);
    for (let v = 1; v < n; v++) children[parent[v]].push(v);
    let best = 0;
    const stack = [[0, 1]];
    while (stack.length) {
        const [v, count] = stack.pop();
        best = Math.max(best, count);
        for (const c of children[v]) stack.push([c, gone[c] ? count : count + 1]);
    }
    return best;
}
