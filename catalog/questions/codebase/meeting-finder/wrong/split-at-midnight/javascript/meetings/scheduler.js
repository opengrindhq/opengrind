'use strict';
// The scheduling service: everyone's calendar, and the questions people ask of them.
const finder = require('./finder.js');
const { formatSlot, formatTime, parseTime } = require('./clock.js');
const { readExport } = require('./exports.js');
const { Person } = require('./person.js');

class Scheduler {
    constructor() {
        this._people = new Map(); // name -> Person; names are compared exactly
    }

    /** Sets when a person works each day, as 'HH:MM' times. The default is 09:00 to 17:00. */
    setHours(person, start, end) {
        this._person(person).setHours(start, end);
    }

    /** Marks a person busy from start up to end, as 'YYYY-MM-DD HH:MM' times. */
    addBusy(person, start, end) {
        this._person(person).addBusy(parseTime(start), parseTime(end));
    }

    /** Marks a person busy for every line of a calendar export, and returns how many busy times it read, counting any it ignores. */
    addCalendar(person, text) {
        const times = readExport(text);
        const target = this._person(person);
        for (const [start, end] of times) target.addBusy(start, end);
        return times.length;
    }

    /** When the earliest meeting of this many minutes that everyone can make starts, or '' if none fits. */
    earliest(people, minutes, after, before) {
        const lo = parseTime(after);
        const hi = parseTime(before);
        if (minutes <= 0 || lo >= hi || people.length === 0) return '';
        const start = finder.earliest(this._group(people), minutes, lo, hi);
        return start === null ? '' : formatTime(start);
    }

    /** When the earliest meeting of this many minutes that at least `need` of the people can make starts, or ''. */
    earliestQuorum(people, need, minutes, after, before) {
        const lo = parseTime(after);
        const hi = parseTime(before);
        if (minutes <= 0 || need <= 0 || lo >= hi) return '';
        const start = finder.earliestQuorum(this._group(people), need, minutes, lo, hi);
        return start === null ? '' : formatTime(start);
    }

    /** Every stretch between after and before when everyone is working and not busy. */
    freeSlots(people, after, before) {
        const lo = parseTime(after);
        const hi = parseTime(before);
        if (lo >= hi || people.length === 0) return [];
        return finder.groupFree(this._group(people), lo, hi).map(([start, end]) => formatSlot(start, end));
    }

    _person(name) {
        let person = this._people.get(name);
        if (person === undefined) {
            person = new Person(name);
            this._people.set(name, person);
        }
        return person;
    }

    /** The people named, each once. Someone never mentioned before works the default hours and is never busy. */
    _group(names) {
        return [...new Set(names)].map((name) => this._people.get(name) ?? new Person(name));
    }
}

module.exports = { Scheduler };
