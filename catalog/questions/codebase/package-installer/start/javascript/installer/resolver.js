'use strict';
// Working out what one install needs: a release for each package, in an order that installs requirements first.

/** Why an install can't go ahead. The message is what install returns. */
class InstallError extends Error {
    constructor(message) {
        super(message);
        this.name = 'InstallError';
    }
}

/**
 * The releases that `request` adds, each after every release it requires.
 *
 * A package already installed, or already chosen for this install, is never chosen again. Throws InstallError
 * when a package has no release the range accepts, or requires itself through others.
 */
function planInstall(registry, installed, request) {
    const plan = new Plan(registry, installed);
    plan.visit(request, null);
    return plan.order;
}

class Plan {
    constructor(registry, installed) {
        this.registry = registry;
        this.installed = installed;
        this.chosen = new Map();    // name -> the release chosen for it in this install
        this.path = [];             // the names being worked on, outermost first
        this.order = [];            // the releases to install, requirements first
    }

    /** Chooses a release for one requirement, then for everything it requires, depth first. */
    visit(need, wantedBy) {
        if (this.path.includes(need.name)) {
            const loop = [...this.path.slice(this.path.indexOf(need.name)), need.name];
            throw new InstallError('cycle: ' + loop.join(' > '));
        }
        const have = this.chosen.get(need.name) || this.installed.find(need.name);
        if (have) {
            return;
        }
        const release = this.registry.highest(need.name, need.wanted);
        if (release === null) throw new InstallError(`missing: ${need}${forWhom(wantedBy)}`);
        this.chosen.set(need.name, release);
        this.path.push(need.name);
        this.visitRequirements(release);
        this.path.pop();
        this.order.push(release);
    }

    visitRequirements(release) {
        for (const requirement of release.requires) this.visit(requirement, release);
    }
}

/** Who asked, for an error message: nothing for the package named in the install itself. */
function forWhom(wantedBy) {
    return wantedBy === null ? '' : ` for ${wantedBy.label()}`;
}

module.exports = { InstallError, planInstall };
