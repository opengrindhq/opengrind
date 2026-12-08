function filterRows(rows, column, op, value) {
    const result = [];
    for (const row of rows) {
        const cell = row[column];
        let keep;
        if (op === 'EQ') keep = cell === value;
        else if (op === 'LT') keep = cell < value;
        else if (op === 'GT') keep = cell > value;
        else keep = cell.includes(value);
        if (keep) result.push(row);
    }
    return result;
}
