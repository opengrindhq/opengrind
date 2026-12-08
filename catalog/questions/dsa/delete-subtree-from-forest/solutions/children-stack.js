function deleteSubtree(parents, target) {
    const n = parents.length;
    const children = Array.from({length: n}, () => []);
    for (let i = 0; i < n; i++) {
        if (parents[i] !== -1) children[parents[i]].push(i);
    }
    const removed = new Array(n).fill(false);
    const stack = [target];
    while (stack.length > 0) {
        const node = stack.pop();
        removed[node] = true;
        for (const c of children[node]) stack.push(c);
    }
    const kept = [];
    for (let i = 0; i < n; i++) {
        if (!removed[i]) kept.push(i);
    }
    return kept;
}
