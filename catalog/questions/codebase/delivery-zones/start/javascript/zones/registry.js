'use strict';
// Every zone the service knows, and which one a point belongs to.
const { checkZone } = require('./checks.js');
const { Zone } = require('./zone.js');

class ZoneRegistry {
    constructor() {
        this.zones = new Map(); // zone id -> Zone, in the order they were added
    }

    add(zoneId, corners) {
        checkZone(zoneId, corners, this.zones);
        const zone = new Zone(zoneId, corners);
        this.zones.set(zoneId, zone);
        return zone;
    }

    get(zoneId) {
        return this.zones.get(zoneId) ?? null;
    }

    /** Every zone the point (x, y) is in. */
    containing(x, y) {
        return [...this.zones.values()].filter((zone) => zone.contains(x, y));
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

module.exports = { ZoneRegistry };
