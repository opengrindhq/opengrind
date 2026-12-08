function validSquare(p1, p2, p3, p4) {
    const points = [p1, p2, p3, p4];
    const d = [];
    for (let i = 0; i < 4; i++) {
        for (let j = i + 1; j < 4; j++) {
            const dx = points[i][0] - points[j][0];
            const dy = points[i][1] - points[j][1];
            d.push(dx * dx + dy * dy);  // squared, so no square roots are needed
        }
    }
    d.sort((a, b) => a - b);
    return d[0] > 0 && d[0] === d[1] && d[1] === d[2] && d[2] === d[3] && d[4] === d[5] && d[4] === 2 * d[0];
}
