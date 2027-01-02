function maxEachRow(grid) {
    const result = [];
    for (let i = 0; i < grid.length; i++) {
        // A sorted copy: the input stays as it was. Without (a, b) => a - b, numbers sort as text.
        const ordered = [...grid[i]].sort((a, b) => a - b);
        const best = ordered[ordered.length - 1];
        result.push(best);
    }
    return result;
}
