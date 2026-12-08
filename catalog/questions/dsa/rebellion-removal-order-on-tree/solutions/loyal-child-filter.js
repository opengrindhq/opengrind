function removeOrder(parent, rebellious) {
    const n = parent.length;
    const hasLoyalChild = new Array(n).fill(false);
    for (let v = 1; v < n; v++) {
        if (rebellious[v] === 0) hasLoyalChild[parent[v]] = true;
    }
    const order = [];
    for (let v = 1; v < n; v++) {
        if (rebellious[v] === 1 && !hasLoyalChild[v]) order.push(v);
    }
    return order;
}
