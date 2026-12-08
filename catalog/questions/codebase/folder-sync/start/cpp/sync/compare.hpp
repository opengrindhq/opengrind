// Compares the source's snapshot with the target's, file by file.
//
// Every file lands in one of four lists:
//
// - same: at the same path on both sides, with the same content; nothing to do;
// - changed: at the same path on both sides, with different content; the source's copy goes over;
// - added: only in the source;
// - gone: only in the target.
//
// Added and gone files are what renames are made from (renames.hpp). Paths are matched by their
// folded form, so a file whose path differs only in case is at the same path on both sides.
#pragma once

#include <vector>

#include "fingerprints.hpp"
#include "snapshot.hpp"

namespace compare {

struct Diff {
    std::vector<FileEntry> same, changed, added, gone;
};

// Whether the source's file must be copied over the target's file at the same path.
inline bool differs(const FileEntry& mine, const FileEntry& theirs, fingerprints::FingerprintReader& reader) {
    if (mine.size != theirs.size) return true;
    if (mine.mtime == theirs.mtime) return false;
    return !reader.sameContent(mine, theirs);
}

inline Diff compare(const Snapshot& source, const Snapshot& target, fingerprints::FingerprintReader& reader) {
    Diff diff;
    for (const auto& item : source.files) {
        auto theirs = target.files.find(item.first);
        if (theirs == target.files.end()) {
            diff.added.push_back(item.second);
        } else if (differs(item.second, theirs->second, reader)) {
            diff.changed.push_back(item.second);
        } else {
            diff.same.push_back(item.second);
        }
    }
    for (const auto& item : target.files) {
        if (source.files.count(item.first) == 0) diff.gone.push_back(item.second);
    }
    return diff;
}

}  // namespace compare
