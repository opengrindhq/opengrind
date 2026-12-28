function checkOrders(n, edges, orders) {
    const results = [];
    for (const order of orders) {
        let ok = order.length === n;
        const pos = new Array(n).fill(-1); // pos[item] is where the item sits in this sequence; -1 means not seen yet
        if (ok) {
            for (let i = 0; i < order.length; i++) {
                const item = order[i];
                if (pos[item] !== -1) { // a repeat, so some other item must be missing
                    ok = false;
                    break;
                }
                pos[item] = i;
            }
        }
        if (ok) {
            for (const [a, b] of edges) {
                if (pos[a] >= pos[b]) { // equal only when a is b, and that can't be satisfied either
                    ok = false;
                    break;
                }
            }
        }
        results.push(ok);
    }
    return results;
}
