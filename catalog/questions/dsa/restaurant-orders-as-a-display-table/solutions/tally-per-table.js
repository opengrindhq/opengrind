function displayTable(orders) {
    const items = [...new Set(orders.map((order) => order[2]))].sort();
    const column = new Map(items.map((food, c) => [food, c]));
    // Table number -> one count per item, in column order.
    const tallies = new Map();
    for (const [, table, food] of orders) {
        const number = Number(table);
        if (!tallies.has(number)) tallies.set(number, new Array(items.length).fill(0));
        tallies.get(number)[column.get(food)] += 1;
    }
    const rows = [["Table", ...items]];
    const numbers = [...tallies.keys()].sort((a, b) => a - b);
    for (const number of numbers) {
        rows.push([String(number), ...tallies.get(number).map(String)]);
    }
    return rows;
}
