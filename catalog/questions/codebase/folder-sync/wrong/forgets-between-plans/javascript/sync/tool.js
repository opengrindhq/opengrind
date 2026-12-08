'use strict';
// FolderSync: works out how to bring the backup in step with the working folder.
//
// The scanners on the two disks write a snapshot each; load them, then ask for the plan:
//
//     const tool = new FolderSync();
//     tool.loadSource(workSnapshotText);
//     tool.loadTarget(backupSnapshotText);
//     tool.plan();                // ['mkdir photos/2025', 'copy notes/todo.txt', ...]
//     tool.fingerprintsRead();    // how many files the plan had to read
//
// The tool only plans. The copier carries the lines out, and the scanners send fresh snapshots
// afterwards, so a snapshot may be loaded again at any time and the next plan uses it.
const { compare } = require('./compare.js');
const { FingerprintReader } = require('./fingerprints.js');
const { countKinds, planLines } = require('./plan.js');
const { findRenames } = require('./renames.js');
const { Snapshot, parseSnapshot } = require('./snapshot.js');

class FolderSync {
    constructor() {
        this._source = new Snapshot();
        this._target = new Snapshot();
        this._reader = new FingerprintReader();
        this._reads = 0;
    }

    /** Takes the whole text of the working folder's snapshot, in place of the last one. */
    loadSource(text) {
        this._source = parseSnapshot(text);
    }

    /** Takes the whole text of the backup's snapshot, in place of the last one. */
    loadTarget(text) {
        this._target = parseSnapshot(text);
    }

    plan() {
        const reader = (this._reader = new FingerprintReader());
        reader.startPlan();
        const diff = compare(this._source, this._target, reader);
        const renames = findRenames(diff.added, diff.gone, reader);
        this._reads = reader.reads;
        return planLines(this._source, this._target, diff, renames);
    }

    /** How many fingerprints the last plan read; 0 before any plan. */
    fingerprintsRead() {
        return this._reads;
    }

    /** One line for the copier's log, such as '3 copy, 1 delete; 12 files read'. */
    summary() {
        const counts = countKinds(this.plan());
        const kinds = ['mkdir', 'rename', 'copy', 'delete', 'rmdir'].filter((k) => counts.has(k)).map((k) => `${counts.get(k)} ${k}`);
        return `${kinds.join(', ') || 'nothing to do'}; ${this._reads} files read`;
    }
}

module.exports = { FolderSync };
