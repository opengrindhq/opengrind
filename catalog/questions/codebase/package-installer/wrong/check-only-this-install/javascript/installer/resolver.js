'use strict';
// Working out what one install needs: a release for each package, in an order that installs requirements first.
//
// The walk is depth first, in the order requirements are listed, with an explicit stack: a chain of any length fits.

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
 * A package already installed, or already chosen for this install, is never chosen again, and every later
 * requirement of it must accept its version. Throws InstallError when a package has no release the range
 * accepts, when a range doesn't accept the version already chosen, or when a package requires itself.
 */
function planInstall(registry, installed, request) {
    const plan = new Plan(registry, installed);
    plan.visit(request, null);
    while (plan.path.length > 0) {
        const top = plan.path[plan.path.length - 1];
        if (top.next < top.release.requires.length) {
            plan.visit(top.release.requires[top.next++], top.release);
        } else {
            plan.path.pop();
            plan.onPath.delete(top.release.name);
            plan.order.push(top.release);
        }
    }
    return plan.order;
}

class Plan {
    constructor(registry, installed) {
        this.registry = registry;
        this.installed = installed;
        this.chosen = new Map();    // name -> the release chosen for it in this install
        this.path = [];             // { release, next } for each release being worked on, outermost first
        this.onPath = new Set();    // the names on the path
        this.order = [];            // the releases to install, requirements first
    }

    /** Chooses a release for one requirement and puts it on the path; its requirements come next. */
    visit(need, wantedBy) {
        if (this.onPath.has(need.name)) {
            const names = this.path.map((step) => step.release.name);
            const loop = [...names.slice(names.indexOf(need.name)), need.name];
            throw new InstallError('cycle: ' + loop.join(' > '));
        }
        const have = this.chosen.get(need.name) || this.installed.find(need.name);
        if (have) {
            if (this.chosen.has(need.name) && !need.wanted.accepts(have.version)) {
                throw new InstallError(`conflict: ${need}${forWhom(wantedBy)}, have ${have.label()}`);
            }
            return;
        }
        const release = this.registry.highest(need.name, need.wanted);
        if (release === null) throw new InstallError(`missing: ${need}${forWhom(wantedBy)}`);
        this.chosen.set(need.name, release);
        this.onPath.add(need.name);
        this.path.push({ release, next: 0 });
    }
}

/** Who asked, for an error message: nothing for the package named in the install itself. */
function forWhom(wantedBy) {
    return wantedBy === null ? '' : ` for ${wantedBy.label()}`;
}

module.exports = { InstallError, planInstall };
