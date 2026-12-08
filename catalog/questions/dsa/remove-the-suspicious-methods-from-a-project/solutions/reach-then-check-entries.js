function remainingMethods(n, k, invocations) {
    const callees = Array.from({ length: n }, () => []);
    for (const [a, b] of invocations) callees[a].push(b);
    const suspicious = new Array(n).fill(false);
    suspicious[k] = true;
    const pending = [k];
    while (pending.length > 0) {
        const method = pending.pop();
        for (const callee of callees[method]) {
            if (!suspicious[callee]) {
                suspicious[callee] = true;
                pending.push(callee);
            }
        }
    }
    for (const [a, b] of invocations) {
        if (suspicious[b] && !suspicious[a]) return Array.from({ length: n }, (_, i) => i);
    }
    const rest = [];
    for (let m = 0; m < n; m++) {
        if (!suspicious[m]) rest.push(m);
    }
    return rest;
}
