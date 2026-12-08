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
    const byKey = (a, b) => byText(a.key, b.key);
    olds.sort(byKey);
    news.sort(byKey);
    const byFolder = new Map(); // folder -> its gone files, in order, taken from the front
    for (const old of olds) {
        const folder = parent(old.key);
        if (!byFolder.has(folder)) byFolder.set(folder, []);
        byFolder.get(folder).push(old);
    }
    const next = new Map(); // folder -> how many of its gone files are taken
    const pairs = [];
    const left = [];
    for (const entry of news) {
        const folder = parent(entry.key);
        const pool = byFolder.get(folder);
        const used = next.get(folder) || 0;
        if (pool !== undefined && used < pool.length) {
            next.set(folder, used + 1);
            pairs.push({ old: pool[used], renamed: entry });
        } else {
            left.push(entry);
        }
    }
    const taken = new Set(pairs.map((pair) => pair.old.key));
    const rest = olds.filter((old) => !taken.has(old.key));
    for (let i = 0; i < Math.min(rest.length, left.length); i++) pairs.push({ old: rest[i], renamed: left[i] });
    return pairs;
}

module.exports = { findRenames };
