'use strict';
// A snapshot: what one folder holds, one line per file, written by the scanner on that disk.
//
//     photos/2024/beach.jpg 2483921 1730000000 9f3a12bc
//     photos/empty/
//
// A file's line has four fields split by spaces: its path, its size in bytes, when it was last
// modified (whole seconds since 1970) and a fingerprint of its content. A line that ends in '/' is
// a folder. The scanner writes one only for a folder that holds nothing, since a folder that holds
// something shows in the paths inside it. Blank lines are skipped.
const { fold, parent, problem } = require('./paths.js');

class SnapshotFormatError extends Error {
    constructor(number, line, why) {
        super(`line ${number}: ${why}: '${line}'`);
        this.name = 'SnapshotFormatError';
        this.number = number;
    }
}

class FileEntry {
    constructor(path, size, mtime, fingerprint) {
        this.path = path; // as the snapshot spells it
        this.size = size; // bytes
        this.mtime = mtime; // seconds since 1970
        this.fingerprint = fingerprint; // look at it through a FingerprintReader, which counts what it reads
        this.key = fold(path); // what the file is found by: its folded path
    }
}

class Snapshot {
    constructor() {
        this.files = new Map(); // folded path -> FileEntry
        this.folders = new Set(); // every folder the snapshot has, as spelled
    }

    addFile(entry) {
        if (this.files.has(entry.key)) throw new Error(`${entry.path} is in the snapshot twice`);
        this.files.set(entry.key, entry);
        this.addFolder(parent(entry.path));
    }

    addFolder(path) {
        if (!path) return;
        this.folders.add(path);
        if (parent(path)) this.folders.add(parent(path));
    }

    totalSize() {
        let total = 0;
        for (const entry of this.files.values()) total += entry.size;
        return total;
    }

    get size() {
        return this.files.size;
    }
}

/** The snapshot written as text, one line per file or empty folder. */
function parseSnapshot(text) {
    const snapshot = new Snapshot();
    text.split(/\r\n|\n|\r/).forEach((raw, index) => {
        const number = index + 1;
        const line = raw.trim();
        if (line === '') return;
        if (line.endsWith('/')) {
            const path = line.slice(0, -1);
            const why = problem(path);
            if (why) throw new SnapshotFormatError(number, line, why);
            snapshot.addFolder(path);
            return;
        }
        try {
            snapshot.addFile(parseFileLine(line));
        } catch (e) {
            throw new SnapshotFormatError(number, line, e.message);
        }
    });
    return snapshot;
}

function parseFileLine(line) {
    const fields = line.split(/\s+/);
    if (fields.length !== 4) throw new Error(`expected 4 fields, found ${fields.length}`);
    const [path, size, mtime, fingerprint] = fields;
    const why = problem(path);
    if (why) throw new Error(why);
    if (!/^[0-9]{1,18}$/.test(size) || !/^[0-9]{1,18}$/.test(mtime)) throw new Error('size and time are whole numbers');
    return new FileEntry(path, Number(size), Number(mtime), fingerprint);
}

module.exports = { Snapshot, FileEntry, SnapshotFormatError, parseSnapshot, parseFileLine };
