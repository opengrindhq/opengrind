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
 * Each file is in one rename at most. Pairs whose files are in the same folder are taken first,
 * then the rest, each in order of the new path and then the old path, skipping a pair once either
 * of its files is taken. Empty files are left out: they cost nothing to copy, and every empty file
 * looks like every other.
 *
 * Only a size found on both sides can make a rename, so only files of such a size are read. Files
 * are grouped by content, and within a group the rule above comes down to matching the sorted
 * lists in turn: first folder by folder, then whatever is left.
 */
function findRenames(added, gone, reader) {
    const news = added.filter((entry) => entry.size > 0);
    const olds = gone.filter((old) => old.size > 0);
    const newSizes = new Set(news.map((entry) => entry.size));
    const shared = new Set(olds.map((old) => old.size).filter((size) => newSizes.has(size)));

    const groups = new Map(); // 'size:fingerprint' -> { olds, news }
    for (const old of olds) {
        if (!shared.has(old.size)) continue;
        const content = `${old.size}:${reader.read(TARGET, old)}`;
        if (!groups.has(content)) groups.set(content, { olds: [], news: [] });
        groups.get(content).olds.push(old);
    }
    for (const entry of news) {
        if (!shared.has(entry.size)) continue;
        const group = groups.get(`${entry.size}:${reader.read(SOURCE, entry)}`);
        if (group !== undefined) group.news.push(entry);
    }

    const renames = [];
    for (const group of groups.values()) {
        if (group.news.length > 0) renames.push(...matchGroup(group.olds, group.news));
    }
    return renames;
}

/** Pairs files that all hold the same content, by the rule in findRenames. */
function matchGroup(olds, news) {
    const ranked = [];
    for (const renamed of news) {
        for (const old of olds) ranked.push({ apart: parent(old.key) !== parent(renamed.key), old, renamed });
    }
    ranked.sort((a, b) => (a.apart - b.apart) || byText(a.renamed.key, b.renamed.key) || byText(a.old.key, b.old.key));
    const takenOld = new Set();
    const takenNew = new Set();
    const pairs = [];
    for (const { old, renamed } of ranked) {
        if (takenOld.has(old.key) || takenNew.has(renamed.key)) continue;
        takenOld.add(old.key);
        takenNew.add(renamed.key);
        pairs.push({ old, renamed });
    }
    return pairs;
}

module.exports = { findRenames };
