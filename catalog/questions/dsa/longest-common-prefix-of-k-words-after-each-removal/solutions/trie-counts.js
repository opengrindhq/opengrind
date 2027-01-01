function longestCommonPrefix(words, k) {
    let total = 1;
    for (const word of words) total += word.length;
    const next = Array.from({ length: total }, () => new Array(26).fill(-1));
    const depth = new Array(total).fill(0);
    const count = new Array(total).fill(0);
    let nodes = 1;

    const paths = [];
    for (const word of words) {
        const path = [0];
        let node = 0;
        count[0]++;
        for (const ch of word) {
            const slot = ch.charCodeAt(0) - 97;
            if (next[node][slot] === -1) {
                next[node][slot] = nodes;
                depth[nodes] = depth[node] + 1;
                nodes++;
            }
            node = next[node][slot];
            count[node]++;
            path.push(node);
        }
        paths.push(path);
    }

    // best[v]: the deepest node in v's subtree with at least k words, or -1.
    const best = new Array(nodes).fill(-1);
    for (let node = nodes - 1; node >= 0; node--) {
        if (count[node] >= k) best[node] = depth[node];
        for (let slot = 0; slot < 26; slot++) {
            const child = next[node][slot];
            if (child !== -1) best[node] = Math.max(best[node], best[child]);
        }
    }

    return paths.map((path) => {
        let onPath = 0; // the longest prefix still shared by k words on the removed word's path
        let offPath = 0; // the longest one in the branches that leave the path
        for (let t = 0; t < path.length; t++) {
            const node = path[t];
            const left = count[node] - 1; // the removed word no longer passes through this node
            if (left >= k) onPath = Math.max(onPath, depth[node]);
            const following = t + 1 < path.length ? path[t + 1] : -1;
            for (let slot = 0; slot < 26; slot++) {
                const child = next[node][slot];
                if (child !== -1 && child !== following) offPath = Math.max(offPath, best[child]);
            }
        }
        return Math.max(onPath, offPath);
    });
}
