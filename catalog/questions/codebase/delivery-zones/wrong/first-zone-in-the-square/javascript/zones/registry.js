'use strict';
// Every zone the service knows, and which one a point belongs to.
const { checkZone } = require('./checks.js');
const { Zone } = require('./zone.js');

// The side of one square of the lookup grid, in metres. A zone is listed in every square its box
// reaches, so a point is only tested against the zones listed in its own square.
const CELL = 1000;
// A zone whose box reaches more squares than this is kept apart and tested on every lookup, so a
// zone as big as the map doesn't fill millions of squares.
const WIDE = 4096;

// Math.floor makes a square of negative coordinates as wide as any other.
const column = (v) => Math.floor(v / CELL);
const keyOf = (c, r) => `${c},${r}`;

class ZoneRegistry {
    constructor() {
        this.zones = new Map(); // zone id -> Zone, in the order they were added
        this.grid = new Map(); // square -> the zones whose box reaches it
        this.wide = []; // zones too big to list square by square
    }

    add(zoneId, corners) {
        checkZone(zoneId, corners, this.zones);
        const zone = new Zone(zoneId, corners);
        this.zones.set(zoneId, zone);
        const { box } = zone;
        const [c0, c1, r0, r1] = [column(box.minX), column(box.maxX), column(box.minY), column(box.maxY)];
        if ((c1 - c0 + 1) * (r1 - r0 + 1) > WIDE) {
            this.wide.push(zone);
            return zone;
        }
        for (let c = c0; c <= c1; c++) {
            for (let r = r0; r <= r1; r++) {
                const key = keyOf(c, r);
                if (!this.grid.has(key)) this.grid.set(key, []);
                this.grid.get(key).push(zone);
            }
        }
        return zone;
    }

    get(zoneId) {
        return this.zones.get(zoneId) ?? null;
    }

    /** Every zone the point (x, y) is in. */
    containing(x, y) {
        const listed = this.grid.get(keyOf(column(x), column(y))) ?? [];
        return [...this.wide, ...listed].filter((zone) => zone.contains(x, y));
    }

    /** The first zone in the point's square that holds the point. */
    find(x, y) {
        for (const zone of this.grid.get(keyOf(column(x), column(y))) ?? []) {
            if (zone.contains(x, y)) return zone;
        }
        return null;
    }

    /**
     * The other zones whose box overlaps this zone's: the ones to look at by eye when a zone is
     * drawn, in case two kitchens now share a street they shouldn't.
     */
    near(zoneId) {
        const zone = this.zones.get(zoneId);
        return [...this.zones.values()].filter((other) => other !== zone && other.box.overlaps(zone.box)).map((other) => other.id);
    }

    get size() {
        return this.zones.size;
    }
}

module.exports = { ZoneRegistry, CELL, WIDE };
