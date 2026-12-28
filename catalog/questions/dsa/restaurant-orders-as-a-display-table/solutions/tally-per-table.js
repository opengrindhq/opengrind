function displayTable(orders) {
    const foods = new Set();
    for (const [, , food] of orders) foods.add(food);
    const items = [...foods].sort();
    const column = new Map(items.map((item, c) => [item, c]));
    // Table number -> one count per item, in column order.
    const tallies = new Map();
    for (const [, table, item] of orders) {
        const number = Number(table);
        if (!tallies.has(number)) tallies.set(number, new Array(items.length).fill(0));
        const row = tallies.get(number);
        const c = column.get(item);
        row[c] += 1;
    }
    const rows = [["Table", ...items]];
    const numbers = [...tallies.keys()].sort((a, b) => a - b);
    for (const nextTable of numbers) {
        const line = [String(nextTable)];
        for (const count of tallies.get(nextTable)) line.push(String(count));
        rows.push(line);
    }
    return rows;
}
