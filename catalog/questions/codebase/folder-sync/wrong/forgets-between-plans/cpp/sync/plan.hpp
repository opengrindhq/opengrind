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
#pragma once

#include <algorithm>
#include <map>
#include <set>
#include <string>
#include <utility>
#include <vector>

#include "compare.hpp"
#include "paths.hpp"
#include "renames.hpp"
#include "snapshot.hpp"

namespace planner {

// The folders to make, outermost first, and the folders to remove, innermost first.
inline std::pair<std::vector<std::string>, std::vector<std::string>> folderChanges(const Snapshot& source, const Snapshot& target) {
    std::set<std::string> mine, theirs;
    for (const std::string& path : source.folders) mine.insert(paths::fold(path));
    for (const std::string& path : target.folders) theirs.insert(paths::fold(path));
    std::vector<std::string> made, removed;
    for (const std::string& path : source.folders) {
        if (theirs.count(paths::fold(path)) == 0) made.push_back(path);
    }
    for (const std::string& path : target.folders) {
        if (mine.count(paths::fold(path)) == 0) removed.push_back(path);
    }
    std::stable_sort(made.begin(), made.end(), [](const std::string& a, const std::string& b) { return paths::fold(a) < paths::fold(b); });
    std::stable_sort(removed.begin(), removed.end(), [](const std::string& a, const std::string& b) { return paths::fold(a) > paths::fold(b); });
    return {made, removed};
}

inline std::vector<std::string> lines(const Snapshot& source, const Snapshot& target, const compare::Diff& diff,
                                      std::vector<renames::Rename> moves) {
    auto folders = folderChanges(source, target);
    std::set<std::string> renamedOld, renamedNew;
    for (const auto& r : moves) {
        renamedOld.insert(r.old.key);
        renamedNew.insert(r.renamed.key);
    }

    std::vector<const FileEntry*> copies, deletes;
    for (const FileEntry& entry : diff.changed) copies.push_back(&entry);
    for (const FileEntry& entry : diff.added) {
        if (renamedNew.count(entry.key) == 0) copies.push_back(&entry);
    }
    for (const FileEntry& entry : diff.gone) {
        if (renamedOld.count(entry.key) == 0) deletes.push_back(&entry);
    }
    auto byKey = [](const FileEntry* a, const FileEntry* b) { return a->key < b->key; };
    std::sort(copies.begin(), copies.end(), byKey);
    std::sort(deletes.begin(), deletes.end(), byKey);
    std::sort(moves.begin(), moves.end(), [](const renames::Rename& a, const renames::Rename& b) { return a.renamed.key < b.renamed.key; });

    std::vector<std::string> out;
    for (const std::string& path : folders.first) out.push_back("mkdir " + path);
    for (const auto& r : moves) out.push_back("rename " + r.old.path + " " + r.renamed.path);
    for (const FileEntry* entry : copies) out.push_back("copy " + entry->path);
    for (const FileEntry* entry : deletes) out.push_back("delete " + entry->path);
    for (const std::string& path : folders.second) out.push_back("rmdir " + path);
    return out;
}

// How many lines of each kind a plan has, for the summary the copier logs.
inline std::map<std::string, int> countKinds(const std::vector<std::string>& plan) {
    std::map<std::string, int> counts;
    for (const std::string& line : plan) counts[line.substr(0, line.find(' '))]++;
    return counts;
}

}  // namespace planner
