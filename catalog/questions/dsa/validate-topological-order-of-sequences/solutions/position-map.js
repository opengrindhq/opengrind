function checkOrders(n, edges, orders) {
    return orders.map(order => {
        if (order.length !== n) return false;
        const pos = new Array(n).fill(-1);
        for (let i = 0; i < order.length; i++) {
            if (pos[order[i]] !== -1) return false;
            pos[order[i]] = i;
        }
        for (const [a, b] of edges) {
            if (pos[a] >= pos[b]) return false;
        }
        return true;
    });
}
