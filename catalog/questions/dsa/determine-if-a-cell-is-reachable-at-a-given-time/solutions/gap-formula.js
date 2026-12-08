function isReachableAtTime(sx, sy, fx, fy, t) {
    const dx = Math.abs(fx - sx);
    const dy = Math.abs(fy - sy);
    if (dx === 0 && dy === 0) return t !== 1;
    return t >= Math.max(dx, dy);
}
