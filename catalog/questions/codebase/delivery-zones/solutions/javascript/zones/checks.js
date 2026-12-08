'use strict';
// What a zone has to look like before the service takes it.
//
// Zones come from the operations team's map tool, which has sent half-drawn shapes before. A zone
// that fails a check is turned away with a ZoneError, and the zones already known stay as they were.
const { twiceArea } = require('./geometry.js');

const LIMIT = 1_000_000; // metres from the centre, in any direction
const ZONE_ID = /^[a-z0-9]+(?:-[a-z0-9]+)*$/;

class ZoneError extends Error {}

const sameCorner = (a, b) => a[0] === b[0] && a[1] === b[1];

/** Throws ZoneError when the zone can't be taken. `known` is a Map of the ids already in use. */
function checkZone(id, corners, known) {
    if (typeof id !== 'string' || !ZONE_ID.test(id)) throw new ZoneError(`not a zone id: ${id}`);
    if (known.has(id)) throw new ZoneError(`zone ${id} already exists`);
    if (corners.length < 3) throw new ZoneError(`zone ${id} has ${corners.length} corners; it needs at least 3`);
    for (const corner of corners) {
        if (corner.length !== 2 || !corner.every(Number.isInteger)) {
            throw new ZoneError(`zone ${id}: a corner is two integers`);
        }
        if (Math.abs(corner[0]) > LIMIT || Math.abs(corner[1]) > LIMIT) {
            throw new ZoneError(`zone ${id}: a corner is outside the map`);
        }
    }
    for (let i = 0; i + 1 < corners.length; i++) {
        if (sameCorner(corners[i], corners[i + 1])) throw new ZoneError(`zone ${id}: a corner twice in a row`);
    }
    if (sameCorner(corners[0], corners[corners.length - 1])) {
        throw new ZoneError(`zone ${id}: the first corner is repeated at the end`);
    }
    if (twiceArea(corners) === 0) throw new ZoneError(`zone ${id} encloses nothing`);
}

module.exports = { checkZone, ZoneError, LIMIT };
