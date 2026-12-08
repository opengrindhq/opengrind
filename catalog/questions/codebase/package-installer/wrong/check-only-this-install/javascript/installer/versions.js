'use strict';
// Version numbers: reading them, ordering them and showing them.

/** Text that isn't a version. */
class BadVersion extends Error {
    constructor(text) {
        super(`not a version: '${text}'`);
        this.name = 'BadVersion';
    }
}

/** A version such as 1.4.2. Versions order by their numbers, the first number first. */
class Version {
    constructor(numbers) {
        this.numbers = [...numbers];
    }

    get major() {
        return this.numbers[0];
    }

    /** Negative, zero or positive, as this version is below, equal to or above the other. */
    compare(other) {
        const length = Math.max(this.numbers.length, other.numbers.length);
        for (let i = 0; i < length; i++) {
            const a = this.numbers[i], b = other.numbers[i];
            if (a === undefined) return -1;
            if (b === undefined) return 1;
            if (a !== b) return a < b ? -1 : 1;
        }
        return 0;
    }

    toString() {
        return this.numbers.join('.');
    }
}

/** The Version that text such as "1.4.2" or "2.0" stands for. Throws BadVersion for anything else. */
function parseVersion(text) {
    const parts = text.trim().split('.');
    if (parts.length < 1 || parts.length > 3) throw new BadVersion(text);
    for (const part of parts) {
        if (!/^[0-9]+$/.test(part) || (part.length > 1 && part[0] === '0')) throw new BadVersion(text);
    }
    const numbers = parts.map(Number);
    while (numbers.length < 3) numbers.push(0);
    return new Version(numbers);
}

/** Whether the text reads as a version. */
function isVersion(text) {
    try {
        parseVersion(text);
    } catch (e) {
        if (e instanceof BadVersion) return false;
        throw e;
    }
    return true;
}

module.exports = { BadVersion, Version, parseVersion, isVersion };
