function buildOrder(n, deps, target) {
    const need = Array.from({ length: n }, () => []);
    const dependents = Array.from({ length: n }, () => []);
    for (const [a, b] of deps) {
        need[a].push(b);
        dependents[b].push(a);
    }
    // Collect every package the target needs, directly or through others.
    const seen = new Array(n).fill(false);
    const members = [target];
    const stack = [target];
    seen[target] = true;
    while (stack.length > 0) {
        const p = stack.pop();
        for (const q of need[p]) {
            if (!seen[q]) {
                seen[q] = true;
                members.push(q);
                stack.push(q);
            }
        }
    }
    const waiting = new Array(n).fill(0);
    const ready = [];
    for (const p of members) {
        waiting[p] = need[p].length;
        if (waiting[p] === 0) ready.push(p);
    }
    const order = [];
    while (ready.length > 0) {
        const p = ready.pop();
        order.push(p);
        for (const d of dependents[p]) {
            if (seen[d] && --waiting[d] === 0) ready.push(d);
        }
    }
    return order.length < members.length ? [] : order;
}
