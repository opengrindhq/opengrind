function reconcile(start, transactions, ending) {
    const diff = new Map();
    const apply = (record, sign) => {
        const [name, value] = record.split(':');
        const before = diff.get(name) || 0;
        const change = sign * Number(value);
        const total = before + change;
        diff.set(name, total);
    };
    for (const record of start) apply(record, 1);
    for (const record of transactions) apply(record, 1);
    // A final count is what the stock should hold, so it is taken away.
    for (const record of ending) apply(record, -1);
    const names = [...diff.keys()].sort();
    const report = [];
    for (const stock of names) {
        const total = diff.get(stock);
        if (total !== 0) report.push(stock + ':' + total);
    }
    return report;
}
