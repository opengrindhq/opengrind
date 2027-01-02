function loyalCustomers(firstCustomers, firstPages, secondCustomers, secondPages) {
    const first = new Map();
    const second = new Map();
    firstCustomers.forEach((customer, i) => {
        if (!first.has(customer)) first.set(customer, new Set());
        first.get(customer).add(firstPages[i]);
    });
    secondCustomers.forEach((customer, i) => {
        if (!second.has(customer)) second.set(customer, new Set());
        second.get(customer).add(secondPages[i]);
    });
    const result = [];
    for (const [customer, pages] of first) {
        if (!second.has(customer)) continue;
        // A page viewed on both days is in the joined set once.
        const together = new Set([...pages, ...second.get(customer)]);
        if (together.size >= 2) result.push(customer);
    }
    return result;
}
