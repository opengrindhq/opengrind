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

// Pairs files that all hold the same content, by the rule in findRenames.
inline void matchGroup(Group& group, std::vector<Rename>& out) {
    std::sort(group.olds.begin(), group.olds.end(), byKey);
    std::sort(group.news.begin(), group.news.end(), byKey);
    std::unordered_map<std::string, std::deque<const FileEntry*>> byFolder;
    for (const FileEntry* old : group.olds) byFolder[paths::parent(old->key)].push_back(old);
    std::unordered_set<const FileEntry*> taken;
    std::vector<const FileEntry*> left;
    for (const FileEntry* entry : group.news) {
        auto pool = byFolder.find(paths::parent(entry->key));
        if (pool != byFolder.end() && !pool->second.empty()) {
            const FileEntry* old = pool->second.front();
            pool->second.pop_front();
            taken.insert(old);
            out.push_back({*old, *entry});
        } else {
            left.push_back(entry);
        }
    }
    std::size_t next = 0;
    for (const FileEntry* old : group.olds) {
        if (next == left.size()) break;
        if (taken.count(old) == 0) out.push_back({*old, *left[next++]});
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
