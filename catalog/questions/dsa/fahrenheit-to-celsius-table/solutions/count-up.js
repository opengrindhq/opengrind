function fahrenheitTable(start, end, step) {
    const rows = [];
    for (let f = start; f <= end; f += step) {
        const product = (f - 32) * 5;
        let c = -18;  // low enough for every f from 1 up
        while (9 * (c + 1) <= product) c++;  // does one degree more still fit?
        rows.push(f + ' ' + c);
    }
    return rows;
}
