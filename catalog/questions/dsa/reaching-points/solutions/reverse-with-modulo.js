function reachingPoints(sx, sy, tx, ty) {
    // Undo moves from the target. Taking the smaller coordinate away again and again is one remainder.
    while (tx > sx && ty > sy && tx !== ty) {
        if (tx > ty) tx %= ty;
        else ty %= tx;
    }
    if (tx === sx && ty === sy) return true;
    // One coordinate is at its start: the other must be a whole number of steps above its start.
    if (tx === sx) {
        const gap = ty - sy;
        const leftover = gap % tx;
        return gap > 0 && leftover === 0;
    }
    if (ty === sy) {
        const gap = tx - sx;
        const leftover = gap % ty;
        return gap > 0 && leftover === 0;
    }
    return false;
}
