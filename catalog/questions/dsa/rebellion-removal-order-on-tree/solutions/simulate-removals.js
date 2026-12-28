function removeOrder(parent, rebellious) {
    const n = parent.length;
    const par = parent.slice();
    const kids = Array.from({ length: n }, () => new Set());
    for (let v = 1; v < n; v++) kids[par[v]].add(v);
    const gone = new Array(n).fill(false);
    const order = [];
    while (true) {
        const loyalKids = new Array(n).fill(0);
        for (let x = 0; x < n; x++) {
            for (const c of kids[x]) {
                if (rebellious[c] === 0) loyalKids[x]++;
            }
        }
        let pick = -1;
        for (let v = 1; v < n; v++) {
            if (!gone[v] && rebellious[v] === 1 && loyalKids[v] === 0) {
                pick = v;
                break;
            }
        }
        if (pick === -1) return order;
        order.push(pick);
        gone[pick] = true;
        const up = par[pick];
        const moved = kids[pick];
        kids[pick] = new Set();
        kids[up].delete(pick);
        for (const c of moved) {
            par[c] = up;
            kids[up].add(c);
        }
    }
}
