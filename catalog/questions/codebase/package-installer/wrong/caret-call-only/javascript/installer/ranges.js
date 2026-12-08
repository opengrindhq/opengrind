'use strict';
// Version ranges, as written after a package's name in a list of requirements.
//
// A range is one or more conditions separated by spaces, and a version must meet all of them:
// ">=1.2.0 <2.0.0" is two conditions. "^" and "~" each stand for a pair of conditions.

const { BadVersion, Version, parseVersion } = require('./versions.js');

const OPERATORS = ['>=', '<=', '>', '<', '=']; // longest first, so ">=" isn't read as ">"

/** Text that isn't a range. */
class BadRange extends Error {
    constructor(text) {
        super(`not a range: '${text}'`);
        this.name = 'BadRange';
    }
}

class Range {
    constructor(text, conditions) {
        this.text = text;               // as written, or "*" when any version will do
        this.conditions = conditions;   // [{ operator, bound }]
    }

    /** Whether the version meets every condition. */
    accepts(version) {
        return this.conditions.every(({ operator, bound }) => meets(version, operator, bound));
    }

    toString() {
        return this.text;
    }
}

const ANY = new Range('*', []);

/** The Range that text such as "^1.4", ">=2.0.0 <3.0.0", "1.2.0" or "*" stands for. Empty text is any version. */
function parseRange(raw) {
    const text = raw.split(/\s+/).filter(Boolean).join(' ');
    if (text === '' || text === '*') return ANY;
    const conditions = [];
    try {
        for (const word of text.split(' ')) conditions.push(...conditionsOf(word));
    } catch (e) {
        if (e instanceof BadVersion) throw new BadRange(text);
        throw e;
    }
    return new Range(text, conditions);
}

/** The conditions one word of a range stands for. */
function conditionsOf(word) {
    if (word === '*') return [];
    if (word.startsWith('^')) {
        const low = parseVersion(word.slice(1));
        // The first number that isn't 0 stays the same, looking no further than the second.
        const keep = low.major > 0 ? 0 : 1;
        return [{ operator: '>=', bound: low }, { operator: '<', bound: firstPast(low, keep) }];
    }
    if (word.startsWith('~')) {
        const low = parseVersion(word.slice(1));
        return [{ operator: '>=', bound: low }, { operator: '<', bound: firstPast(low, 2) }];
    }
    for (const operator of OPERATORS) {
        if (word.startsWith(operator)) return [{ operator, bound: parseVersion(word.slice(operator.length)) }];
    }
    return [{ operator: '=', bound: parseVersion(word) }];
}

/** The lowest version above `version` whose first `keep` numbers are not all the same as its own. */
function firstPast(version, keep) {
    const numbers = [...version.numbers];
    numbers[keep] += 1;
    for (let place = keep + 1; place < numbers.length; place++) numbers[place] = 0;
    return new Version(numbers);
}

function meets(version, operator, bound) {
    const order = version.compare(bound);
    switch (operator) {
        case '=': return order === 0;
        case '>=': return order >= 0;
        case '>': return order > 0;
        case '<=': return order <= 0;
        default: return order < 0;
    }
}

module.exports = { ANY, BadRange, Range, parseRange };
