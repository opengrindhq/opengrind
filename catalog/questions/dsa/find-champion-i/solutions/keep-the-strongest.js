function findChampion(grid) {
    let champion = 0;
    for (let team = 1; team < grid.length; team++) {
        // One cell settles this game, and the weaker of the two teams is out.
        const wins = grid[team][champion];
        if (wins === 1) champion = team;
    }
    return champion;
}
