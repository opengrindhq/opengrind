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
        const [x1, y1] = points[i];
        const steps = new Map();
        for (let j = 0; j < n; j++) {
            if (j === i) continue;
            const [x2, y2] = points[j];
            let dx = x2 - x1;
            let dy = y2 - y1;
            // A line runs both ways: turn the step to point right, or straight up.
            if (dx < 0 || (dx === 0 && dy < 0)) {
                dx = -dx;
                dy = -dy;
            }
            const g = gcd(Math.abs(dx), Math.abs(dy));
            // Dividing by the common factor gives every point on one line the same key.
            const key = (dx / g) * 100000 + dy / g;
            steps.set(key, (steps.get(key) || 0) + 1);
        }
        let most = 0;
        for (const others of steps.values()) most = Math.max(most, others);
        const through = most + 1;  // the anchor is on the line too
        best = Math.max(best, through);
    }
    return best;
}
