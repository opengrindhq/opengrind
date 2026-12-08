'use strict';
// Paths inside a synced folder, as snapshots write them: relative to the folder's top and split by
// '/', such as 'photos/2024/beach.jpg'. A file at the top has no '/' in its path, and its folder is
// the top itself, written ''.
//
// The backup disk doesn't tell upper case from lower case, so 'Photos/Beach.JPG' and
// 'photos/beach.jpg' name the same file there. Code that compares paths compares fold(path); what
// the plan prints keeps the spelling the snapshot gave.

const ALLOWED = /^[A-Za-z0-9._-]*$/;

/** The form two paths are compared in. */
function fold(path) {
    return path.toLowerCase();
}

/** The folder a path is in: 'photos/2024/beach.jpg' gives 'photos/2024', 'notes.txt' gives ''. */
function parent(path) {
    const cut = path.lastIndexOf('/');
    return cut >= 0 ? path.slice(0, cut) : '';
}

/** The last part of a path: 'photos/2024/beach.jpg' gives 'beach.jpg'. */
function name(path) {
    return path.slice(path.lastIndexOf('/') + 1);
}

/** Why a path can't be synced, or null when it can. */
function problem(path) {
    if (path === '') return 'empty path';
    if (path.startsWith('/')) return 'path starts at the root of the disk';
    for (const part of path.split('/')) {
        if (part === '' || part === '.' || part === '..') return `path has a part '${part}'`;
        if (!ALLOWED.test(part)) return "path has a character snapshots don't write";
    }
    return null;
}

/** Orders two strings by their characters, for sort(). */
function byText(a, b) {
    return a < b ? -1 : a > b ? 1 : 0;
}

module.exports = { fold, parent, name, problem, byText };
