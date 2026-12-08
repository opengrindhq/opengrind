'use strict';
// Fingerprints of file content, and what reading them costs.
//
// A snapshot carries each file's fingerprint, but on a real disk working one out means reading the
// whole file, which is what makes a sync slow. So the tool never takes a fingerprint straight from
// a FileEntry: it asks a FingerprintReader, which counts each file it reads.

const SOURCE = 'source';
const TARGET = 'target';

/** Reads fingerprints for one plan. A file looked at twice is read once. */
class FingerprintReader {
    constructor() {
        this.known = new Map(); // 'side:folded path' -> fingerprint
        this.reads = 0;
    }

    read(side, entry) {
        const key = `${side}:${entry.key}`;
        if (!this.known.has(key)) {
            this.known.set(key, entry.fingerprint);
            this.reads++;
        }
        return this.known.get(key);
    }

    /** Whether a source file and a target file hold the same bytes. Two empty files always do. */
    sameContent(mine, theirs) {
        if (mine.size !== theirs.size) return false;
        if (mine.size === 0) return true;
        return this.read(SOURCE, mine) === this.read(TARGET, theirs);
    }
}

module.exports = { FingerprintReader, SOURCE, TARGET };
