function maxHeightOfTriangle(red, blue) {
    let best = 0;
    for (const [start, other] of [[red, blue], [blue, red]]) {
        const counts = [start, other];
        let row = 0;
        while (true) {
            row++;
            const side = (row - 1) % 2;
            if (counts[side] < row) break;
            counts[side] -= row;
        }
        best = Math.max(best, row - 1);
    }
    return best;
}
