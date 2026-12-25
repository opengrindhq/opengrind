function isSelfCrossing(distance) {
    const dirs = [[0, 1], [-1, 0], [0, -1], [1, 0]];
    let x = 0, y = 0;
    const seen = new Set(["0,0"]);
    for (let i = 0; i < distance.length; i++) {
        const [dx, dy] = dirs[i % 4];
        for (let step = 0; step < distance[i]; step++) {
            x += dx;
            y += dy;
            const point = `${x},${y}`;
            if (seen.has(point)) return true;
            seen.add(point);
        }
    }
    return false;
}
