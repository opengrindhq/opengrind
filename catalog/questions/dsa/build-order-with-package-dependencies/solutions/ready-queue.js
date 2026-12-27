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
        const found = []; // packages met for the first time here
        for (const q of need[p]) {
            if (!seen[q]) {
                seen[q] = true;
                members.push(q);
                found.push(q);
            }
        }
        for (const q of found) stack.push(q);
    }
    // How many unbuilt packages each member still waits for.
    const waiting = new Array(n).fill(0);
    const ready = [];
    for (const m of members) {
        waiting[m] = need[m].length;
        if (waiting[m] === 0) ready.push(m);
    }
    const order = [];
    while (ready.length > 0) {
        const built = ready.pop();
        order.push(built);
        const freed = []; // packages left with nothing to wait for
        for (const d of dependents[built]) {
            if (!seen[d]) continue;
            const left = waiting[d] - 1;
            waiting[d] = left;
            if (left === 0) freed.push(d);
        }
        for (const d of freed) ready.push(d);
    }
    // Each member left unbuilt waits for another left unbuilt, so there is a cycle.
    return order.length < members.length ? [] : order;
}
