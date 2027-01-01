function countCells(n, q) {
    let count = 0;
    for (let row = 1; row <= n; row++) {
        const column = q - row;
        if (1 <= column && column <= n) count++;
    }
    return count;
}
