'use strict';
// Finds the files that moved.
//
// A file that left one path in the target and turned up at another in the source, with the same
// content, was moved or renamed. Renaming it on the backup disk is instant, while deleting it and
// copying it again means sending every byte, so the plan renames such files instead.
const { SOURCE, TARGET } = require('./fingerprints.js');
const { name, parent, byText } = require('./paths.js');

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

    const pairs = [];
    for (const entry of added) {
        if (!entry.size) continue;
        for (const old of byContent.get(`${entry.size}:${reader.read(SOURCE, entry)}`) || []) {
            pairs.push({ elsewhere: parent(old.key) !== parent(entry.key), apart: name(old.key) !== name(entry.key), old, renamed: entry });
        }
    }
    pairs.sort((a, b) => (a.elsewhere - b.elsewhere) || (a.apart - b.apart) || byText(a.renamed.key, b.renamed.key) || byText(a.old.key, b.old.key));

    const renames = [];
    const takenOld = new Set();
    const takenNew = new Set();
    for (const { old, renamed } of pairs) {
        if (takenOld.has(old.key) || takenNew.has(renamed.key)) continue;
        takenOld.add(old.key);
        takenNew.add(renamed.key);
        renames.push({ old, renamed });
    }
    return renames;
}

module.exports = { findRenames };
