'use strict';
// Plane geometry on the city's map.
//
// A position is a point [x, y]: whole metres east and north of the city centre, so west and south
// of it are negative. Every coordinate is an integer, and the products met here stay far below 2^53,
// so every test is exact.

/** The turn from o to a to b: above zero for a left turn, below zero for a right turn, zero on a line. */
function cross(o, a, b) {
    return (a[0] - o[0]) * (b[1] - o[1]) - (a[1] - o[1]) * (b[0] - o[0]);
}

/** Whether p lies on the segment from a to b, both ends included. */
function onSegment(p, a, b) {
    if (cross(a, b, p) !== 0) return false;
    return Math.min(a[0], b[0]) <= p[0] && p[0] <= Math.max(a[0], b[0])
        && Math.min(a[1], b[1]) <= p[1] && p[1] <= Math.max(a[1], b[1]);
}

/** Twice the area the corners enclose (shoelace formula), kept doubled so it stays a whole number. */
function twiceArea(corners) {
    let total = 0;
    corners.forEach((current, i) => {
        const previous = corners[(i + corners.length - 1) % corners.length];
        total += previous[0] * current[1] - current[0] * previous[1];
    });
    return total;
}

/** The smallest upright rectangle around a shape. */
class Box {
    constructor(minX, minY, maxX, maxY) {
        this.minX = minX;
        this.minY = minY;
        this.maxX = maxX;
        this.maxY = maxY;
    }

    static around(points) {
        const xs = points.map((p) => p[0]);
        const ys = points.map((p) => p[1]);
        return new Box(Math.min(...xs), Math.min(...ys), Math.max(...xs), Math.max(...ys));
    }

    get width() { return this.maxX - this.minX; }

    get height() { return this.maxY - this.minY; }

    contains(x, y) {
        return this.minX <= x && x <= this.maxX && this.minY <= y && y <= this.maxY;
    }

    overlaps(other) {
        return !(other.minX > this.maxX || other.maxX < this.minX || other.minY > this.maxY || other.maxY < this.minY);
    }
}

module.exports = { cross, onSegment, twiceArea, Box };
