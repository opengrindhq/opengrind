function sortItems(n, m, group, beforeItems) {
    const groupOf = new Array(n);
    let total = m;
    for (let i = 0; i < n; i++) {
        groupOf[i] = group[i] === -1 ? total++ : group[i];
    }
    const itemAdj = Array.from({ length: n }, () => []);
    const groupAdj = Array.from({ length: total }, () => []);
    const itemNeed = new Array(n).fill(0);
    const groupNeed = new Array(total).fill(0);
    for (let item = 0; item < n; item++) {
        for (const before of beforeItems[item]) {
            itemAdj[before].push(item);
            itemNeed[item]++;
            if (groupOf[before] !== groupOf[item]) {
                groupAdj[groupOf[before]].push(groupOf[item]);
                groupNeed[groupOf[item]]++;
            }
        }
    }
    const itemOrder = orderNodes(n, itemAdj, itemNeed);
    const groupOrder = orderNodes(total, groupAdj, groupNeed);
    if (itemOrder === null || groupOrder === null) return [];

    const members = Array.from({ length: total }, () => []);
    for (const item of itemOrder) members[groupOf[item]].push(item);
    const result = [];
    for (const g of groupOrder) {
        for (const item of members[g]) result.push(item);
    }
    return result;
}

function orderNodes(count, adj, need) {
    const queue = [];
    for (let v = 0; v < count; v++) {
        if (need[v] === 0) queue.push(v);
    }
    const order = [];
    for (let head = 0; head < queue.length; head++) {
        const v = queue[head];
        order.push(v);
        for (const w of adj[v]) {
            if (--need[w] === 0) queue.push(w);
        }
    }
    return order.length === count ? order : null;
}
