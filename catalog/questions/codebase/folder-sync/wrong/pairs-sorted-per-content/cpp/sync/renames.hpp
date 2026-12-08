// Finds the files that moved.
//
// A file that left one path in the target and turned up at another in the source, with the same
// content, was moved or renamed. Renaming it on the backup disk is instant, while deleting it and
// copying it again means sending every byte, so the plan renames such files instead.
#pragma once

#include <algorithm>
#include <deque>
#include <map>
#include <string>
#include <unordered_map>
#include <unordered_set>
#include <utility>
#include <vector>

#include "fingerprints.hpp"
#include "paths.hpp"
#include "snapshot.hpp"

namespace renames {

// A target file `old` that becomes the source file `renamed`.
struct Rename {
    FileEntry old;
    FileEntry renamed;
};

// The gone and added files that hold one content.
struct Group {
    std::vector<const FileEntry*> olds, news;
};

inline bool byKey(const FileEntry* a, const FileEntry* b) {
    return a->key < b->key;
}

// A possible rename of one old file to one new file.
struct Candidate {
    bool apart;
    const FileEntry* old;
    const FileEntry* renamed;
};

// Pairs files that all hold the same content, by the rule in findRenames.
inline void matchGroup(Group& group, std::vector<Rename>& out) {
    std::vector<Candidate> ranked;
    for (const FileEntry* entry : group.news) {
        for (const FileEntry* old : group.olds) {
            ranked.push_back({paths::parent(old->key) != paths::parent(entry->key), old, entry});
        }
    }
    std::sort(ranked.begin(), ranked.end(), [](const Candidate& a, const Candidate& b) {
        if (a.apart != b.apart) return a.apart < b.apart;
        if (a.renamed->key != b.renamed->key) return a.renamed->key < b.renamed->key;
        return a.old->key < b.old->key;
    });
    std::unordered_set<const FileEntry*> takenOld, takenNew;
    for (const Candidate& c : ranked) {
        if (takenOld.count(c.old) > 0 || takenNew.count(c.renamed) > 0) continue;
        takenOld.insert(c.old);
        takenNew.insert(c.renamed);
        out.push_back({*c.old, *c.renamed});
    }
}

// The renames that turn gone target files into added source files.
//
// Each file is in one rename at most. Pairs whose files are in the same folder are taken first,
// then the rest, each in order of the new path and then the old path, skipping a pair once either
// of its files is taken. Empty files are left out: they cost nothing to copy, and every empty file
// looks like every other.
//
// Only a size found on both sides can make a rename, so only files of such a size are read. Files
// are grouped by content, and within a group the rule above comes down to matching the sorted
// lists in turn: first folder by folder, then whatever is left.
inline std::vector<Rename> findRenames(const std::vector<FileEntry>& added, const std::vector<FileEntry>& gone,
                                       fingerprints::FingerprintReader& reader) {
    std::unordered_set<long long> addedSizes, shared;
    for (const FileEntry& entry : added) {
        if (entry.size > 0) addedSizes.insert(entry.size);
    }
    for (const FileEntry& old : gone) {
        if (old.size > 0 && addedSizes.count(old.size) > 0) shared.insert(old.size);
    }

    std::map<std::pair<long long, std::string>, Group> groups;  // (size, fingerprint) -> files
    for (const FileEntry& old : gone) {
        if (shared.count(old.size) > 0) groups[{old.size, reader.read(fingerprints::TARGET, old)}].olds.push_back(&old);
    }
    for (const FileEntry& entry : added) {
        if (shared.count(entry.size) == 0) continue;
        auto group = groups.find({entry.size, reader.read(fingerprints::SOURCE, entry)});
        if (group != groups.end()) group->second.news.push_back(&entry);
    }

    std::vector<Rename> renames;
    for (auto& item : groups) {
        if (!item.second.news.empty()) matchGroup(item.second, renames);
    }
    return renames;
}

}  // namespace renames
