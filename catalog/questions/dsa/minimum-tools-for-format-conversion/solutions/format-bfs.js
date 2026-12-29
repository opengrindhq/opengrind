function minTools(tools, source, target) {
    if (source === target) return [];
    const holders = new Map();
    tools.forEach((tool, i) => {
        for (const fmt of tool) {
            if (!holders.has(fmt)) holders.set(fmt, []);
            holders.get(fmt).push(i);
        }
    });
    // For each format reached: [the format before it, the tool that reached it].
    const reached = new Map();
    const known = new Set([source]);
    const used = new Array(tools.length).fill(false);
    const queue = [source];
    for (let head = 0; head < queue.length; head++) {
        const cur = queue[head];
        for (const i of holders.get(cur) || []) {
            if (used[i]) continue;
            used[i] = true;
            for (const nxt of tools[i]) {
                if (!known.has(nxt)) {
                    known.add(nxt);
                    reached.set(nxt, [cur, i]);
                    queue.push(nxt);
                }
            }
        }
    }
    const path = [];
    let fmt = target;
    while (reached.has(fmt)) {
        const [prev, via] = reached.get(fmt);
        path.push(via);
        fmt = prev;
    }
    return path.reverse();
}
