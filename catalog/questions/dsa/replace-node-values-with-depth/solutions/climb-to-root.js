function replaceWithDepth(nodes) {
    const out = nodes.slice();
    // Slots of the real nodes, in list order. Real node number k owns slots 2k + 1 and 2k + 2.
    const real = [];
    for (let slot = 0; slot < nodes.length; slot++) {
        if (nodes[slot] !== -1) real.push(slot);
    }
    for (const pos of real) {
        const path = [pos];
        while (path[path.length - 1] !== 0) {
            path.push(real[Math.floor((path[path.length - 1] - 1) / 2)]);
        }
        const depth = path.length - 1;
        out[pos] = depth;
    }
    return out;
}
