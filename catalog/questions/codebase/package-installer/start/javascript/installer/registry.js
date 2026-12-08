'use strict';
// The registry: every release anyone has published.

const { parseRequirements } = require('./requirements.js');
const { parseVersion } = require('./versions.js');

/** One published version of a package, and what it requires. */
class Release {
    constructor(name, version, requires) {
        this.name = name;           // such as "log"
        this.version = version;     // as shown, such as "1.4.2"
        this.requires = requires;   // [Requirement], in the order listed
    }

    label() {
        return `${this.name}@${this.version}`;
    }
}

class Registry {
    constructor() {
        this._releases = [];
    }

    /** Adds a release. Publishing a version that is already there replaces what it requires. */
    publish(name, version, requires) {
        const release = new Release(name, parseVersion(version).toString(), parseRequirements(requires));
        const at = this._releases.findIndex((old) => old.name === name && old.version === release.version);
        if (at >= 0) this._releases[at] = release;
        else this._releases.push(release);
    }

    /** Every release of the package, in the order published. */
    releases(name) {
        return this._releases.filter((release) => release.name === name);
    }

    /** The release of the package with the highest version the range accepts, or null. */
    highest(name, wanted) {
        let best = null;
        for (const release of this.releases(name)) {
            if (!wanted.accepts(parseVersion(release.version))) continue;
            if (best === null || release.version > best.version) best = release;
        }
        return best;
    }

    get size() {
        return this._releases.length;
    }
}

module.exports = { Release, Registry };
