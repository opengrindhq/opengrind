function validSquare(p1, p2, p3, p4) {
    const points = [p1, p2, p3, p4];
    const dists = [];
    for (let i = 0; i < 4; i++) {
        for (let j = i + 1; j < 4; j++) {
            const p = points[i], q = points[j];
            const dx = p[0] - q[0];
            const dy = p[1] - q[1];
            const squared = dx * dx + dy * dy;  // squared, so no square roots are needed
            dists.push(squared);
        }
    }
    dists.sort((a, b) => a - b);
    const side = dists[0];
    const sidesMatch = side > 0 && side === dists[1] && side === dists[2] && side === dists[3];
    const firstDiagonalFits = dists[4] === 2 * side;
    const secondDiagonalFits = dists[5] === 2 * side;
    return sidesMatch && firstDiagonalFits && secondDiagonalFits;
}
