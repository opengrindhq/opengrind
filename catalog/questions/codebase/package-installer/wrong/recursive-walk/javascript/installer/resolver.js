'use strict';
// Working out what one install needs: a release for each package, in an order that installs requirements first.
//
// The walk is depth first, in the order requirements are listed, and calls itself for each requirement.

/** Why an install can't go ahead. The message is what install returns. */
class InstallError extends Error {
    constructor(message) {
        super(message);
        this.name = 'InstallError';
    }
}

/** The releases that `request` adds, each after every release it requires. */
function planInstall(registry, installed, request) {
    const plan = new Plan(registry, installed);
    plan.visit(request, null);
    return plan.order;
}

class Plan {
    constructor(registry, installed) {
        this.registry = registry;
        this.installed = installed;
        this.chosen = new Map();
        this.path = [];
        this.onPath = new Set();
        this.order = [];
    }

    /** Chooses a release for one requirement, then for everything it requires, by calling itself. */
    visit(need, wantedBy) {
        if (this.onPath.has(need.name)) {
            const loop = [...this.path.slice(this.path.indexOf(need.name)), need.name];
            throw new InstallError('cycle: ' + loop.join(' > '));
        }
        const have = this.chosen.get(need.name) || this.installed.find(need.name);
        if (have) {
            if (!need.wanted.accepts(have.version)) {
                throw new InstallError(`conflict: ${need}${forWhom(wantedBy)}, have ${have.label()}`);
            }
            return;
        }
        const release = this.registry.highest(need.name, need.wanted);
        if (release === null) throw new InstallError(`missing: ${need}${forWhom(wantedBy)}`);
        this.chosen.set(need.name, release);
        this.onPath.add(need.name);
        this.path.push(need.name);
        this.visitRequirements(release);
        this.path.pop();
        this.onPath.delete(need.name);
        this.order.push(release);
    }

    visitRequirements(release) {
        release.requires.forEach((requirement) => this.visit(requirement, release));
    }
}

/** Who asked, for an error message: nothing for the package named in the install itself. */
function forWhom(wantedBy) {
    return wantedBy === null ? '' : ` for ${wantedBy.label()}`;
}

module.exports = { InstallError, planInstall };
