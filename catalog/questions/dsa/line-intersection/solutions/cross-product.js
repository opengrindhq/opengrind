function lineIntersection(a, b, p, q) {
    const abx = b[0] - a[0], aby = b[1] - a[1];
    const pqx = q[0] - p[0], pqy = q[1] - p[1];
    const apx = p[0] - a[0], apy = p[1] - a[1];
    // How far off PQ the walk starts, and how much of that one step of AB closes.
    const off = cross(apx, apy, pqx, pqy);
    const closes = cross(abx, aby, pqx, pqy);
    if (closes === 0) return [-1, -1];
    const steps = off / closes;
    const x = a[0] + steps * abx, y = a[1] + steps * aby;
    return [x, y];
}

// Twice the area of the triangle between two arrows, with a sign for the side.
function cross(ux, uy, vx, vy) {
    return ux * vy - uy * vx;
}
