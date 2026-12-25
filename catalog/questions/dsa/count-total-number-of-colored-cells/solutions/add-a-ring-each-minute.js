function coloredCells(n) {
    let total = 1; // the first cell
    for (let minute = 2; minute <= n; minute++) {
        const steps = minute - 1; // how far the new cells are from the first cell
        const added = 4 * steps;
        total += added;
    }
    return total;
}
