function minConversions(fromCodes, toCodes, source, target) {
    if (source === target) return 0;
    const graph = new Map();
    for (let i = 0; i < fromCodes.length; i++) {
        if (!graph.has(fromCodes[i])) graph.set(fromCodes[i], []);
        graph.get(fromCodes[i]).push(toCodes[i]);
    }
    const dist = new Map([[source, 0]]);
    const queue = [source];
    let head = 0;
    while (head < queue.length) {
        const cur = queue[head++];
        for (const nxt of graph.get(cur) || []) {
            if (!dist.has(nxt)) {
                dist.set(nxt, dist.get(cur) + 1);
                if (nxt === target) return dist.get(nxt);
                queue.push(nxt);
            }
        }
    }
    return -1;
}
