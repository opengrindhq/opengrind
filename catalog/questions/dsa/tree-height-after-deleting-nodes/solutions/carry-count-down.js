function heightAfterDeletions(parent, deleted) {
    const n = parent.length;
    const gone = new Array(n).fill(false);
    for (const d of deleted) gone[d] = true;
    const children = Array.from({length: n}, () => []);
    for (let i = 1; i < n; i++) children[parent[i]].push(i);
    let best = 0;
    const stack = [[0, 1]];
    while (stack.length) {
        const [v, count] = stack.pop();
        best = Math.max(best, count);
        for (const c of children[v]) {
            const passed = gone[c] ? count : count + 1;
            stack.push([c, passed]);
        }
    }
    return best;
}
