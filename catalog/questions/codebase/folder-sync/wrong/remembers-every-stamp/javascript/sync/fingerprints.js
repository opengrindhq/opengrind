'use strict';
// Fingerprints of file content, and what reading them costs.
//
// A snapshot carries each file's fingerprint, but on a real disk working one out means reading the
// whole file, which is what makes a sync slow. So the tool never takes a fingerprint straight from
// a FileEntry: it asks a FingerprintReader, which counts each file it reads.

const SOURCE = 'source';
const TARGET = 'target';

/** What tells a file that changed from one that didn't. */
function stamp(entry) {
    return `${entry.size}:${entry.mtime}:${entry.fingerprint}`;
}

/**
 * Reads fingerprints for every plan of one tool, and remembers them.
 *
 * A file is read again only when its line in a newer snapshot has a new size, time or
 * fingerprint; a file looked at twice in one plan is read once.
 */
class FingerprintReader {
    constructor() {
        this.known = new Map(); // 'side:folded path' -> { stamp, fingerprint }
        this.reads = 0;
    }

    startPlan() {
        this.reads = 0;
    }

    read(side, entry) {
        const key = `${side}:${entry.key}:${stamp(entry)}`;
        const seen = this.known.get(key);
        if (seen !== undefined && seen.stamp === stamp(entry)) return seen.fingerprint;
        this.known.set(key, { stamp: stamp(entry), fingerprint: entry.fingerprint });
        this.reads++;
        return entry.fingerprint;
    }

    /** Whether a source file and a target file hold the same bytes. Two empty files always do. */
    sameContent(mine, theirs) {
        if (mine.size !== theirs.size) return false;
        if (mine.size === 0) return true;
        return this.read(SOURCE, mine) === this.read(TARGET, theirs);
    }
}

module.exports = { FingerprintReader, SOURCE, TARGET };
