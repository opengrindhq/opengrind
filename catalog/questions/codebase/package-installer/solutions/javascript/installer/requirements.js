'use strict';
// What a release requires: a package name and the range of its versions that will do.

const { ANY, parseRange } = require('./ranges.js');

const NAME = /^[a-z0-9][a-z0-9-]*$/;

/** A requirement that can't be read. */
class BadRequirement extends Error {
    constructor(message) {
        super(message);
        this.name = 'BadRequirement';
    }
}

class Requirement {
    constructor(name, wanted) {
        this.name = name;       // a package name, such as "log"
        this.wanted = wanted;   // the Range of its versions that will do
    }

    toString() {
        return `${this.name} ${this.wanted}`;
    }
}

/** One requirement, such as "log ^1.4" or "log" for any version. */
function parseRequirement(raw) {
    const text = raw.trim();
    const space = text.indexOf(' ');
    const name = space < 0 ? text : text.slice(0, space);
    const rest = space < 0 ? '' : text.slice(space + 1);
    if (!NAME.test(name)) throw new BadRequirement(`not a package name: '${name}'`);
    return new Requirement(name, rest.trim() ? parseRange(rest) : ANY);
}

/** A list of requirements separated by commas, in the order written: "log ^1.4, json >=2.0.0 <3.0.0". */
function parseRequirements(text) {
    const requirements = [];
    const names = new Set();
    for (const part of text.split(',')) {
        if (!part.trim()) continue;
        const requirement = parseRequirement(part);
        if (names.has(requirement.name)) throw new BadRequirement(`${requirement.name} is listed twice`);
        names.add(requirement.name);
        requirements.push(requirement);
    }
    return requirements;
}

module.exports = { NAME, BadRequirement, Requirement, parseRequirement, parseRequirements };
