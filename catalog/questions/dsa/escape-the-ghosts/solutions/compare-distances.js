function escapeGhosts(ghosts, target) {
    const mine = Math.abs(target[0]) + Math.abs(target[1]);
    for (const [x, y] of ghosts) {
        if (Math.abs(x - target[0]) + Math.abs(y - target[1]) <= mine) return false;
    }
    return true;
}
