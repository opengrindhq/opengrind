'use strict';
// One delivery zone: a part of the city drawn as a polygon, with an id.
//
// The corners go around the zone in order, and each corner is joined to the next by a straight side.
// The sides never cross each other. A point on a side, or on a corner, is in the zone: a kitchen
// delivers to both sides of the street that bounds it.
const { Box, onSegment, twiceArea } = require('./geometry.js');

class Zone {
    constructor(id, corners) {
        this.id = id;
        this.corners = corners.map(([x, y]) => [x, y]);
        this.sides = this.corners.map((corner, i) => [corner, this.corners[(i + 1) % this.corners.length]]);
        this.box = Box.around(this.corners);
        this.size = Math.abs(twiceArea(this.corners)); // twice the area, in square metres
    }

    get areaKm2() {
        return this.size / 2 / 1_000_000;
    }

    /** Whether the point (x, y) is in the zone, its border included. */
    contains(x, y) {
        if (!this.box.contains(x, y)) return false;
        if (this.onBorder(x, y)) return true;
        return this.crossings(x, y) % 2 === 1;
    }

    onBorder(x, y) {
        return this.sides.some(([a, b]) => onSegment([x, y], a, b));
    }

    /**
     * How many sides a ray from (x, y) toward larger x passes through. A point that is not on the
     * border is inside when that number is odd.
     */
    crossings(x, y) {
        let count = 0;
        for (const [[ax, ay], [bx, by]] of this.sides) {
            if (ay === by) continue;
            if (Math.min(ay, by) <= y && y <= Math.max(ay, by) && y !== by) {
                const at = ax + ((y - ay) * (bx - ax)) / (by - ay);
                if (at > x) count++;
            }
        }
        return count;
    }
}

module.exports = { Zone };
