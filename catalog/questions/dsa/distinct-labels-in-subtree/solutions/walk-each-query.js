function distinctInSubtrees(parent, labels, queries) {
    const n = parent.length;
    const children = Array.from({ length: n }, () => []);
    for (let v = 1; v < n; v++) children[parent[v]].push(v);
    const answers = [];
    for (const u of queries) {
        const subtree = [u]; // the nodes found so far; it grows as we walk it
        const seen = new Set();
        for (let i = 0; i < subtree.length; i++) {
            const v = subtree[i];
            seen.add(labels[v]);
            for (const c of children[v]) subtree.push(c);
        }
        answers.push(seen.size);
    }
    return answers;
}
