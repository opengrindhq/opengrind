function loyalCustomers(firstCustomers, firstPages, secondCustomers, secondPages) {
    const first = new Map();
    firstCustomers.forEach((c, i) => {
        if (!first.has(c)) first.set(c, new Set());
        first.get(c).add(firstPages[i]);
    });
    const second = new Map();
    secondCustomers.forEach((c, i) => {
        if (!second.has(c)) second.set(c, new Set());
        second.get(c).add(secondPages[i]);
    });
    const result = [];
    for (const [customer, pages] of first) {
        if (!second.has(customer)) continue;
        const all = new Set([...pages, ...second.get(customer)]);
        if (all.size >= 2) result.push(customer);
    }
    return result;
}
