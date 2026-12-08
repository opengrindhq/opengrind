'use strict';
// The installer the tests call: publish releases, install packages, list what is installed.

const { parseRange } = require('./ranges.js');
const { Registry } = require('./registry.js');
const { NAME, Requirement } = require('./requirements.js');
const { InstallError, planInstall } = require('./resolver.js');

/** What is installed: at most one release of each package, in the order installed. */
class Installed {
    constructor() {
        this._releases = [];
    }

    /** The installed release of the package, or null. */
    find(name) {
        return this._releases.find((release) => release.name === name) || null;
    }

    add(release) {
        this._releases.push(release);
    }

    releases() {
        return [...this._releases];
    }

    get size() {
        return this._releases.length;
    }
}

/** Releases in order of package name. */
function byName(releases) {
    return releases.sort((a, b) => (a.name < b.name ? -1 : a.name > b.name ? 1 : 0));
}

function labels(releases) {
    return releases.map((release) => release.label()).join(' ');
}

class Installer {
    constructor() {
        this._registry = new Registry();
        this._installed = new Installed();
    }

    /** Adds a release to the registry, such as publish("app", "1.0.0", "log ^1.4, json"). */
    publish(name, version, requirements) {
        name = name.trim();
        if (!NAME.test(name)) throw new Error(`not a package name: '${name}'`);
        this._registry.publish(name, version, requirements);
    }

    /** Installs the package and what it requires. Returns what it installed, requirements first, or why not. */
    install(name, wanted) {
        const request = new Requirement(name.trim(), parseRange(wanted));
        let order;
        try {
            order = planInstall(this._registry, this._installed, request);
        } catch (e) {
            if (e instanceof InstallError) return e.message;
            throw e;
        }
        for (const release of order) this._installed.add(release);
        return labels(order);
    }

    /** Every installed release, by package name. */
    installed() {
        return labels(byName(this._installed.releases()));
    }
}

module.exports = { Installer };
