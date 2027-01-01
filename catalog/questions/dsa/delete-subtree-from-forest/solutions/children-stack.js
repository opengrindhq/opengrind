function deleteSubtree(parents, target) {
    const n = parents.length;
    const children = Array.from({length: n}, () => []);
    for (let i = 0; i < n; i++) {
        const parent = parents[i];
        if (parent !== -1) children[parent].push(i);
    }
    const removed = new Array(n).fill(false);
    const stack = [target];
    while (stack.length > 0) {
        const node = stack.pop();
        removed[node] = true;
        const below = children[node];
        for (const child of below) stack.push(child);
    }
    const kept = [];
    for (let i = 0; i < n; i++) {
        if (!removed[i]) kept.push(i);
    }
    return kept;
}
