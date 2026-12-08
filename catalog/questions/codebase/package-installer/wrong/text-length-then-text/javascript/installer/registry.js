'use strict';
// The registry: every release anyone has published, kept by package name.

const { parseRequirements } = require('./requirements.js');
const { parseVersion } = require('./versions.js');

/** One published version of a package, and what it requires. */
class Release {
    constructor(name, version, requires) {
        this.name = name;           // such as "log"
        this.version = version;     // a Version
        this.requires = requires;   // [Requirement], in the order listed
    }

    label() {
        return `${this.name}@${this.version}`;
    }
}

/** Shorter text first, and text order between texts of one length. */
function byTextLength(x, y) {
    if (x.length !== y.length) return x.length - y.length;
    return x < y ? -1 : x > y ? 1 : 0;
}

class Registry {
    constructor() {
        this._byName = new Map();       // name -> Map(version text -> Release)
        this._newestFirst = new Map();  // name -> [Release], highest version first; dropped when the package gets a release
    }

    /** Adds a release. Publishing a version that is already there replaces what it requires. */
    publish(name, version, requires) {
        const number = parseVersion(version);
        if (!this._byName.has(name)) this._byName.set(name, new Map());
        this._byName.get(name).set(number.toString(), new Release(name, number, parseRequirements(requires)));
        this._newestFirst.delete(name);
    }

    /** Every release of the package, highest version first. */
    releases(name) {
        let order = this._newestFirst.get(name);
        if (order === undefined) {
            const found = this._byName.get(name);
            order = found ? [...found.values()].sort((a, b) => byTextLength(b.version.toString(), a.version.toString())) : [];
            this._newestFirst.set(name, order);
        }
        return order;
    }

    /** The release of the package with the highest version the range accepts, or null. */
    highest(name, wanted) {
        for (const release of this.releases(name)) {
            if (wanted.accepts(release.version)) return release;
        }
        return null;
    }

    get size() {
        let total = 0;
        for (const found of this._byName.values()) total += found.size;
        return total;
    }
}

module.exports = { Release, Registry };
