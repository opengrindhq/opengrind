function fahrenheitTable(start, end, step) {
    const rows = [];
    for (let f = start; f <= end; f += step) {
        rows.push(f + ' ' + Math.floor((f - 32) * 5 / 9));
    }
    return rows;
}
