function filterRows(rows, column, op, value) {
    let i = 0;
    while (i < rows.length) {
        const cell = rows[i][column];
        let keep;
        if (op === 'EQ') keep = cell === value;
        else if (op === 'LT') keep = cell < value;
        else if (op === 'GT') keep = cell > value;
        else keep = cell.includes(value);
        if (keep) {
            i++;
        } else {
            const moved = rows.length - 1 - i;
            // Close the gap: every later row moves one place forward.
            for (let j = i; j < i + moved; j++) rows[j] = rows[j + 1];
            rows.pop();
        }
    }
    return rows;
}
