class DetectSquares {
    constructor() {
        // Copies of each distinct point, keyed by "x,y".
        this.counts = new Map();
    }

    add(point) {
        const key = `${point[0]},${point[1]}`;
        this.counts.set(key, (this.counts.get(key) || 0) + 1);
    }

    count(point) {
        const x = point[0], y = point[1];
        let ways = 0;
        for (const [key, c] of this.counts) {
            const [px, py] = key.split(',').map(Number);
            if (px === x || Math.abs(px - x) !== Math.abs(py - y)) continue;
            const a = this.counts.get(`${px},${y}`) || 0;
            const b = this.counts.get(`${x},${py}`) || 0;
            ways += c * a * b;
        }
        return ways;
    }
}
