// Finds the files that moved.
//
// A file that left one path in the target and turned up at another in the source, with the same
// content, was moved or renamed. Renaming it on the backup disk is instant, while deleting it and
// copying it again means sending every byte, so the plan renames such files instead.
#pragma once

#include <algorithm>
#include <string>
#include <unordered_map>
#include <unordered_set>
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

struct Pair {
    bool otherFolder;
    bool apart;
    const FileEntry* old;
    const FileEntry* renamed;
};

// The renames that turn gone target files into added source files.
//
// Each file is in one rename at most. When files could pair up in more than one way, every possible
// pair is ranked and the pairs are taken best first, skipping a pair once either of its files is
// taken. Empty files are left out: they cost nothing to copy, and every empty file looks like every
// other.
inline std::vector<Rename> findRenames(const std::vector<FileEntry>& added, const std::vector<FileEntry>& gone,
                                       fingerprints::FingerprintReader& reader) {
    std::unordered_map<std::string, std::vector<const FileEntry*>> byContent;
    for (const FileEntry& old : gone) {
        if (old.size > 0) {
            byContent[std::to_string(old.size) + ":" + reader.read(fingerprints::TARGET, old)].push_back(&old);
        }
    }

    std::vector<Pair> pairs;
    for (const FileEntry& entry : added) {
        if (entry.size == 0) continue;
        auto found = byContent.find(std::to_string(entry.size) + ":" + reader.read(fingerprints::SOURCE, entry));
        if (found == byContent.end()) continue;
        for (const FileEntry* old : found->second) {
            bool otherFolder = paths::parent(old->key) != paths::parent(entry.key);
            bool apart = paths::name(old->key) != paths::name(entry.key);
            pairs.push_back({otherFolder, apart, old, &entry});
        }
    }
    std::sort(pairs.begin(), pairs.end(), [](const Pair& a, const Pair& b) {
        if (a.otherFolder != b.otherFolder) return a.otherFolder < b.otherFolder;
        if (a.apart != b.apart) return a.apart < b.apart;
        if (a.renamed->key != b.renamed->key) return a.renamed->key < b.renamed->key;
        return a.old->key < b.old->key;
    });

    std::vector<Rename> renames;
    std::unordered_set<std::string> takenOld, takenNew;
    for (const Pair& pair : pairs) {
        if (takenOld.count(pair.old->key) > 0 || takenNew.count(pair.renamed->key) > 0) continue;
        takenOld.insert(pair.old->key);
        takenNew.insert(pair.renamed->key);
        renames.push_back({*pair.old, *pair.renamed});
    }
    return renames;
}

}  // namespace renames
