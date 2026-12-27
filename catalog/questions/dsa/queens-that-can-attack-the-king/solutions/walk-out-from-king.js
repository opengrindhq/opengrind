/**
 * @param {number[][]} queens
 * @param {number[]} king
 * @return {number[][]}
 */
function queensAttackTheKing(queens, king) {
    const occupied = new Set(queens.map(([x, y]) => x * 8 + y));
    const [kx, ky] = king;
    const attackers = [];
    for (let dx = -1; dx <= 1; dx++) {
        for (let dy = -1; dy <= 1; dy++) {
            if (dx === 0 && dy === 0) continue;
            let x = kx + dx, y = ky + dy;
            while (x >= 0 && x < 8 && y >= 0 && y < 8) {
                if (occupied.has(x * 8 + y)) {
                    attackers.push([x, y]);
                    break;
                }
                x += dx;
                y += dy;
            }
        }
    }
    return attackers;
}
