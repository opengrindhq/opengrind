'use strict';
// Compares the source's snapshot with the target's, file by file.
//
// Every file lands in one of four lists:
//
// - same: at the same path on both sides, with the same content; nothing to do;
// - changed: at the same path on both sides, with different content; the source's copy goes over;
// - added: only in the source;
// - gone: only in the target.
//
// Added and gone files are what renames are made from (renames.js). Paths are matched by their
// folded form, so a file whose path differs only in case is at the same path on both sides.

/** Whether the source's file must be copied over the target's file at the same path. */
function differs(mine, theirs, reader) {
    if (mine.size !== theirs.size) return true;
    if (mine.mtime === theirs.mtime) return false;
    return !reader.sameContent(mine, theirs);
}

function compare(source, target, reader) {
    const same = [];
    const changed = [];
    const added = [];
    for (const [key, mine] of source.files) {
        const theirs = target.files.get(key);
        if (theirs === undefined) added.push(mine);
        else if (differs(mine, theirs, reader)) changed.push(mine);
        else same.push(mine);
    }
    const gone = [];
    for (const [key, theirs] of target.files) {
        if (!source.files.has(key)) gone.push(theirs);
    }
    return { same, changed, added, gone };
}

module.exports = { compare, differs };
