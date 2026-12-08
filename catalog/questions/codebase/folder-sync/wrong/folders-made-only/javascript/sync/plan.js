'use strict';
// Turns a comparison into the plan's lines, in the order the copier carries them out.
//
//     mkdir photos/2025
//     rename photos/img_0412.jpg photos/2025/beach.jpg
//     copy notes/todo.txt
//     delete drafts/old.txt
//     rmdir drafts
//
// Folders are made before anything is put in them, and removed after everything has left them.
// Within each kind, lines are in order of their folded path; renames by their new path.
const { fold, byText } = require('./paths.js');

function planLines(source, target, diff, renames) {
    const [made, removed] = folderChanges(source, target);
    const renamedOld = new Set(renames.map((r) => r.old.key));
    const renamedNew = new Set(renames.map((r) => r.renamed.key));

    const copies = [...diff.changed, ...diff.added.filter((entry) => !renamedNew.has(entry.key))];
    const deletes = diff.gone.filter((entry) => !renamedOld.has(entry.key));
    const byKey = (a, b) => byText(a.key, b.key);

    return [
        ...made.map((path) => `mkdir ${path}`),
        ...[...renames].sort((a, b) => byText(a.renamed.key, b.renamed.key)).map((r) => `rename ${r.old.path} ${r.renamed.path}`),
        ...copies.sort(byKey).map((entry) => `copy ${entry.path}`),
        ...deletes.sort(byKey).map((entry) => `delete ${entry.path}`),
        ...removed.map((path) => `rmdir ${path}`),
    ];
}

/** The folders to make, outermost first, and the folders to remove, innermost first. */
function folderChanges(source, target) {
    const mine = new Set([...source.folders].map(fold));
    const theirs = new Set([...target.folders].map(fold));
    const made = [...source.folders].filter((path) => !theirs.has(fold(path)));
    const removed = [...target.folders].filter((path) => !source.folders.has(path));
    made.sort((a, b) => byText(fold(a), fold(b)));
    removed.sort((a, b) => byText(fold(b), fold(a)));
    return [made, removed];
}

/** How many lines of each kind a plan has, for the summary the copier logs. */
function countKinds(lines) {
    const counts = new Map();
    for (const line of lines) {
        const kind = line.split(' ', 1)[0];
        counts.set(kind, (counts.get(kind) || 0) + 1);
    }
    return counts;
}

module.exports = { planLines, folderChanges, countKinds };
