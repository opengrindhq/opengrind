'use strict';
// Reads the zone file the operations team's map tool exports.
//
// One zone per line: its id, then its corners as x,y pairs in kilometres, split by spaces:
//
//     old-town   0,0 0.8,0 0.8,0.6 0,0.6
//     harbour    1.25,-0.4 2.5,-0.4 2.5,0.75
//
// A coordinate has at most three places after the point, since the map is kept in whole metres.
// Blank lines and lines starting with '#' are skipped.
const { ZoneError } = require('./checks.js');

const KILOMETRES = /^([+-]?)(\d+)(?:\.(\d{1,3}))?$/;

/** A coordinate in kilometres, such as '-1.25', as whole metres: -1250. */
function metres(text) {
    const found = KILOMETRES.exec(text);
    if (!found) throw new ZoneError(`not a coordinate: ${text}`);
    const [, sign, whole, fraction = ''] = found;
    const value = Number(whole) * 1000 + Number(fraction.padEnd(3, '0'));
    return sign === '-' ? -value : value;
}

/** [{ zone, corners }] in the order the file lists them, corners as [x, y] in metres. */
function readZones(text) {
    const zones = [];
    text.split(/\r\n|\n|\r/).forEach((raw, index) => {
        const line = raw.trim();
        if (line === '' || line.startsWith('#')) return;
        const [zone, ...pairs] = line.split(/\s+/);
        const corners = pairs.map((pair) => {
            const comma = pair.indexOf(',');
            if (comma < 0) throw new ZoneError(`line ${index + 1}: a corner is x,y, not ${pair}`);
            try {
                return [metres(pair.slice(0, comma)), metres(pair.slice(comma + 1))];
            } catch (e) {
                if (e instanceof ZoneError) throw new ZoneError(`line ${index + 1}: ${e.message}`);
                throw e;
            }
        });
        zones.push({ zone, corners });
    });
    return zones;
}

module.exports = { metres, readZones };
