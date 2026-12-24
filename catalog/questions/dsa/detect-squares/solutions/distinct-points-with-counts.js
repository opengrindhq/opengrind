class DetectSquares {
    constructor() {
        this.counts = new Map();  // "x,y" -> how many copies are stored
    }

    add(point) {
        const key = `${point[0]},${point[1]}`;
        this.counts.set(key, (this.counts.get(key) || 0) + 1);
    }

    count(point) {
        const [x, y] = point;
        let ways = 0;
        for (const [key, copies] of this.counts) {
            const [px, py] = key.split(',').map(Number);
            const width = Math.abs(px - x), height = Math.abs(py - y);
            let squares = 0;
            // Equal and above zero: this point can be the corner across from the query.
            if (width === height && width > 0) {
                // The other two corners have no choice left. A missing point has no copies.
                const onRow = this.counts.get(`${px},${y}`) || 0;
                const onColumn = this.counts.get(`${x},${py}`) || 0;
                squares = copies * onRow * onColumn;
            }
            ways += squares;
        }
        return ways;
    }
}
