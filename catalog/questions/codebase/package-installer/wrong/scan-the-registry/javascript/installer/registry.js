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

class Registry {
    constructor() {
        this._all = [];
    }

    /** Adds a release. Publishing a version that is already there replaces what it requires. */
    publish(name, version, requires) {
        const number = parseVersion(version);
        const release = new Release(name, number, parseRequirements(requires));
        const at = this._all.findIndex((old) => old.name === name && old.version.compare(number) === 0);
        if (at >= 0) this._all[at] = release;
        else this._all.push(release);
    }

    /** Every release of the package, highest version first. */
    releases(name) {
        return this._all.filter((release) => release.name === name).sort((a, b) => b.version.compare(a.version));
    }

    /** The release of the package with the highest version the range accepts, or null. */
    highest(name, wanted) {
        for (const release of this.releases(name)) {
            if (wanted.accepts(release.version)) return release;
        }
        return null;
    }

    get size() {
        return this._all.length;
    }
}

module.exports = { Release, Registry };
