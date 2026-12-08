function reconcile(start, transactions, ending) {
    const diff = new Map();
    const apply = (record, sign) => {
        const colon = record.indexOf(':');
        const name = record.slice(0, colon);
        diff.set(name, (diff.get(name) || 0) + sign * Number(record.slice(colon + 1)));
    };
    for (const record of start) apply(record, 1);
    for (const record of transactions) apply(record, 1);
    for (const record of ending) apply(record, -1);
    return [...diff.keys()]
        .sort()
        .filter((name) => diff.get(name) !== 0)
        .map((name) => name + ':' + diff.get(name));
}
