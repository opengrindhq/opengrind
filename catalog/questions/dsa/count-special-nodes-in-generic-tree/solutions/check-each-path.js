function countSpecialNodes(encoding) {
    const n = encoding.length / 2;
    const values = [encoding[0]];
    const parent = [-1];
    let pos = 1;
    for (let node = 0; node < n; node++) {
        const k = encoding[pos++];
        for (let j = 0; j < k; j++) {
            values.push(encoding[pos++]);
            parent.push(node);
        }
    }
    let count = 0;
    for (let i = 0; i < n; i++) {
        const path = [];
        let up = i;
        while (up !== -1) {
            path.push(up);
            up = parent[up];
        }
        const different = new Set();
        for (const p of path) different.add(values[p]);
        if (different.size === path.length) count++;
    }
    return count;
}
