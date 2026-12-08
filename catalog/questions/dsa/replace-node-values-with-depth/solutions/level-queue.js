function replaceWithDepth(nodes) {
    const out = nodes.slice();
    const queue = [[0, 0]];
    let head = 0;
    let next = 1;
    while (head < queue.length) {
        const [pos, depth] = queue[head++];
        out[pos] = depth;
        for (let s = 0; s < 2; s++) {
            if (next < nodes.length && nodes[next] !== -1) {
                queue.push([next, depth + 1]);
            }
            next++;
        }
    }
    return out;
}
