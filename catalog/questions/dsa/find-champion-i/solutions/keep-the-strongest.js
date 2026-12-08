function findChampion(grid) {
    let champion = 0;
    for (let team = 1; team < grid.length; team++) {
        if (grid[team][champion] === 1) champion = team;
    }
    return champion;
}
