// FolderSync: works out how to bring the backup in step with the working folder.
//
// The scanners on the two disks write a snapshot each; load them, then ask for the plan:
//
//     FolderSync tool;
//     tool.loadSource(workSnapshotText);
//     tool.loadTarget(backupSnapshotText);
//     tool.plan();               // {"mkdir photos/2025", "copy notes/todo.txt", ...}
//     tool.fingerprintsRead();   // how many files the plan had to read
//
// The tool only plans. The copier carries the lines out, and the scanners send fresh snapshots
// afterwards, so a snapshot may be loaded again at any time and the next plan uses it.
#pragma once

#include <map>
#include <string>
#include <vector>

#include "compare.hpp"
#include "fingerprints.hpp"
#include "plan.hpp"
#include "renames.hpp"
#include "snapshot.hpp"

class FolderSync {
public:
    // Takes the whole text of the working folder's snapshot, in place of the last one.
    void loadSource(const std::string& text) {
        source_ = parseSnapshot(text);
    }

    // Takes the whole text of the backup's snapshot, in place of the last one.
    void loadTarget(const std::string& text) {
        target_ = parseSnapshot(text);
    }

    std::vector<std::string> plan() {
        reader_ = fingerprints::FingerprintReader();
        reader_.startPlan();
        compare::Diff diff = compare::compare(source_, target_, reader_);
        std::vector<renames::Rename> moves = renames::findRenames(diff.added, diff.gone, reader_);
        reads_ = reader_.reads;
        return planner::lines(source_, target_, diff, moves);
    }

    // How many fingerprints the last plan read; 0 before any plan.
    int fingerprintsRead() const {
        return reads_;
    }

    // One line for the copier's log, such as "3 copy, 1 delete; 12 files read".
    std::string summary() {
        std::map<std::string, int> counts = planner::countKinds(plan());
        std::string kinds;
        for (const char* kind : {"mkdir", "rename", "copy", "delete", "rmdir"}) {
            auto found = counts.find(kind);
            if (found == counts.end()) continue;
            if (!kinds.empty()) kinds += ", ";
            kinds += std::to_string(found->second) + " " + kind;
        }
        return (kinds.empty() ? std::string("nothing to do") : kinds) + "; " + std::to_string(reads_) + " files read";
    }

private:
    Snapshot source_;
    Snapshot target_;
    fingerprints::FingerprintReader reader_;
    int reads_ = 0;
};
