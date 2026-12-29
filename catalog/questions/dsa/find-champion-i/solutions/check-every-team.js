function findChampion(grid) {
    const n = grid.length;
    for (let team = 0; team < n; team++) {
        // Go down the team's column until a stronger team turns up.
        let beatenBy = -1;
        for (let other = 0; other < n; other++) {
            if (grid[other][team] === 1) {
                beatenBy = other;
                break;
            }
        }
        if (beatenBy === -1) return team;
    }
    return -1;
}
