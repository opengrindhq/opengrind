function sortItems(n, m, group, beforeItems) {
    // Each ungrouped item gets a group of its own, numbered after the real groups.
    const groupOf = new Array(n);
    let spare = m;
    for (let i = 0; i < n; i++) {
        groupOf[i] = group[i] === -1 ? spare++ : group[i];
    }
    const total = spare;

    const itemNext = Array.from({ length: n }, () => []);
    const itemNeed = new Array(n).fill(0);
    const groupNext = Array.from({ length: total }, () => []);
    const groupNeed = new Array(total).fill(0);
    for (let item = 0; item < n; item++) {
        for (const before of beforeItems[item]) {
            itemNext[before].push(item);
            itemNeed[item]++;
            const beforeGroup = groupOf[before];
            const itemGroup = groupOf[item];
            if (beforeGroup !== itemGroup) {
                groupNext[beforeGroup].push(itemGroup);
                groupNeed[itemGroup]++;
            }
        }
    }

    const itemOrder = orderNodes(itemNext, itemNeed);
    const groupOrder = orderNodes(groupNext, groupNeed);
    if (itemOrder === null || groupOrder === null) return [];

    // Read in item order, so each group's members come out in item order too.
    const members = Array.from({ length: total }, () => []);
    for (const v of itemOrder) members[groupOf[v]].push(v);
    const result = [];
    for (const placed of groupOrder) {
        const block = members[placed];
        for (const v of block) result.push(v);
    }
    return result;
}

function orderNodes(nextNodes, need) {
    // One list is both the waiting line and the result. It starts with the free nodes. We walk it from
    // the front, and a node that becomes free is added at the end, so this same loop reaches it later.
    const order = [];
    for (let v = 0; v < need.length; v++) {
        if (need[v] === 0) order.push(v);
    }
    for (let at = 0; at < order.length; at++) {
        for (const w of nextNodes[order[at]]) {
            need[w]--;
            if (need[w] === 0) order.push(w);
        }
    }
    return order.length === need.length ? order : null;
}
