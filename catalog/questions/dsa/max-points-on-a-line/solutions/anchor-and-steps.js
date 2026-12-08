function gcd(a, b) {
    while (b !== 0) {
        [a, b] = [b, a % b];
    }
    return a;
}

function maxPoints(points) {
    const n = points.length;
    let best = Math.min(n, 2);
    for (let i = 0; i < n; i++) {
        const steps = new Map();
        for (let j = 0; j < n; j++) {
            if (j === i) continue;
            let dx = points[j][0] - points[i][0];
            let dy = points[j][1] - points[i][1];
            if (dx < 0 || (dx === 0 && dy < 0)) {
                dx = -dx;
                dy = -dy;
            }
            const g = gcd(Math.abs(dx), Math.abs(dy));
            const key = (dx / g) * 100000 + dy / g;
            steps.set(key, (steps.get(key) || 0) + 1);
        }
        for (const count of steps.values()) {
            best = Math.max(best, count + 1);
        }
    }
    return best;
}
