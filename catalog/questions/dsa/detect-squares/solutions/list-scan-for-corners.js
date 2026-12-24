class DetectSquares {
    constructor() {
        this.points = [];  // every point added, copies included
    }

    add(point) {
        this.points.push([point[0], point[1]]);
    }

    copiesAt(x, y) {
        let copies = 0;
        for (const [px, py] of this.points) {
            if (px === x && py === y) copies++;
        }
        return copies;
    }

    count(point) {
        const [x, y] = point;
        let ways = 0;
        for (const [px, py] of this.points) {
            const width = Math.abs(px - x), height = Math.abs(py - y);
            let squares = 0;
            if (width === height && width > 0) {
                // Count the copies of each of the two other corners by scanning the whole list.
                const onRow = this.copiesAt(px, y);
                const onColumn = this.copiesAt(x, py);
                squares = onRow * onColumn;
            }
            ways += squares;
        }
        return ways;
    }
}
