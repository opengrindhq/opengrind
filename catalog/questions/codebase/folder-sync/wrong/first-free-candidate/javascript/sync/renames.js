'use strict';
// Finds the files that moved.
//
// A file that left one path in the target and turned up at another in the source, with the same
// content, was moved or renamed. Renaming it on the backup disk is instant, while deleting it and
// copying it again means sending every byte, so the plan renames such files instead.
const { SOURCE, TARGET } = require('./fingerprints.js');
const { parent, byText } = require('./paths.js');

/**
 * The renames that turn gone target files into added source files, as {old, renamed}.
 *
 * Each file is in one rename at most. When files could pair up in more than one way, every possible
 * pair is ranked and the pairs are taken best first, skipping a pair once either of its files is
 * taken. Empty files are left out: they cost nothing to copy, and every empty file looks like every
 * other.
 */
function findRenames(added, gone, reader) {
    const byContent = new Map(); // 'size:fingerprint' -> gone files
    for (const old of gone) {
        if (!old.size) continue;
        const content = `${old.size}:${reader.read(TARGET, old)}`;
        if (!byContent.has(content)) byContent.set(content, []);
        byContent.get(content).push(old);
    }

    const renames = [];
    const takenOld = new Set();
    const order = added.filter((entry) => entry.size).sort((a, b) => byText(a.key, b.key));
    for (const entry of order) {
        const free = (byContent.get(`${entry.size}:${reader.read(SOURCE, entry)}`) || []).filter((old) => !takenOld.has(old.key));
        if (free.length === 0) continue;
        const here = free.filter((old) => parent(old.key) === parent(entry.key));
        const old = (here.length > 0 ? here : free).reduce((best, other) => (byText(other.key, best.key) < 0 ? other : best));
        takenOld.add(old.key);
        renames.push({ old, renamed: entry });
    }
    return renames;
}

module.exports = { findRenames };
