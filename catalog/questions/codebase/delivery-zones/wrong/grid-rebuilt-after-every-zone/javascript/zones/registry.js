'use strict';
// Every zone the service knows, and which one a point belongs to.
const { checkZone } = require('./checks.js');
const { Zone } = require('./zone.js');

// The side of one square of the lookup grid, in metres. A zone is listed in every square its box
// reaches, so a point is only tested against the zones listed in its own square.
const CELL = 1000;

// Math.floor makes a square of negative coordinates as wide as any other.
const column = (v) => Math.floor(v / CELL);
const keyOf = (c, r) => `${c},${r}`;

class ZoneRegistry {
    constructor() {
        this.zones = new Map(); // zone id -> Zone, in the order they were added
        this.grid = null; // square -> the zones whose box reaches it, built on the first lookup
    }

    add(zoneId, corners) {
        checkZone(zoneId, corners, this.zones);
        const zone = new Zone(zoneId, corners);
        this.zones.set(zoneId, zone);
        this.grid = null;
        return zone;
    }

    get(zoneId) {
        return this.zones.get(zoneId) ?? null;
    }

    buildGrid() {
        this.grid = new Map();
        for (const zone of this.zones.values()) {
            const { box } = zone;
            for (let c = column(box.minX); c <= column(box.maxX); c++) {
                for (let r = column(box.minY); r <= column(box.maxY); r++) {
                    const key = keyOf(c, r);
                    if (!this.grid.has(key)) this.grid.set(key, []);
                    this.grid.get(key).push(zone);
                }
            }
        }
    }

    /** Every zone the point (x, y) is in. */
    containing(x, y) {
        if (this.grid === null) this.buildGrid();
        const listed = this.grid.get(keyOf(column(x), column(y))) ?? [];
        return listed.filter((zone) => zone.contains(x, y));
    }

    /**
     * The zone the point (x, y) belongs to, or null when no zone covers it.
     *
     * Zones may overlap, as when a campus has its own zone inside a district's. The smaller zone is
     * the more specific one, so it wins; of two the same size, the smaller id wins.
     */
    find(x, y) {
        let best = null;
        for (const zone of this.containing(x, y)) {
            if (best === null || zone.size < best.size || (zone.size === best.size && zone.id < best.id)) {
                best = zone;
            }
        }
        return best;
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

module.exports = { ZoneRegistry, CELL };
