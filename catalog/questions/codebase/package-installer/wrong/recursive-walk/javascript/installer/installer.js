'use strict';
// The installer the tests call: publish releases, install and remove packages, list what is installed.

const { parseRange } = require('./ranges.js');
const { Registry } = require('./registry.js');
const { NAME, Requirement } = require('./requirements.js');
const { InstallError, planInstall } = require('./resolver.js');

/**
 * What is installed: at most one release of each package, which ones were asked for by name, and how many
 * installed releases require each package. A release is removed once nothing asks for it.
 */
class Installed {
    constructor() {
        this._releases = new Map();     // name -> the installed release
        this._askedFor = new Set();     // names an install named itself
        this._neededBy = new Map();     // name -> how many installed releases require it
    }

    /** The installed release of the package, or null. */
    find(name) {
        return this._releases.get(name) || null;
    }

    add(release) {
        this._releases.set(release.name, release);
        for (const requirement of release.requires) {
            this._neededBy.set(requirement.name, (this._neededBy.get(requirement.name) || 0) + 1);
        }
    }

    askFor(name) {
        this._askedFor.add(name);
    }

    /** Stops asking for the package, then removes every release nothing asks for or requires any more. */
    remove(name) {
        if (!this._askedFor.delete(name)) return [];
        const removed = [];
        const stack = [name];
        while (stack.length > 0) {
            const next = stack.pop();
            if (this._askedFor.has(next) || (this._neededBy.get(next) || 0) > 0 || !this._releases.has(next)) continue;
            const release = this._releases.get(next);
            this._releases.delete(next);
            removed.push(release);
            for (const requirement of release.requires) {
                this._neededBy.set(requirement.name, this._neededBy.get(requirement.name) - 1);
                stack.push(requirement.name);
            }
        }
        return removed;
    }

    releases() {
        return [...this._releases.values()];
    }

    get size() {
        return this._releases.size;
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
        this._installed.askFor(request.name);
        return labels(order);
    }

    /** Removes the package, if an install named it, and everything only it needed. Returns what went, by name. */
    remove(name) {
        return labels(byName(this._installed.remove(name.trim())));
    }

    /** Every installed release, by package name. */
    installed() {
        return labels(byName(this._installed.releases()));
    }
}

module.exports = { Installer };
