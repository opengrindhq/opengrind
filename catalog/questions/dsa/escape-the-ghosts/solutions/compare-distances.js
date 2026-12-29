function escapeGhosts(ghosts, target) {
    const mine = Math.abs(target[0]) + Math.abs(target[1]);
    for (let i = 0; i < ghosts.length; i++) {
        const dx = Math.abs(ghosts[i][0] - target[0]);
        const dy = Math.abs(ghosts[i][1] - target[1]);
        const theirs = dx + dy;
        if (theirs <= mine) return false;
    }
    return true;
}
