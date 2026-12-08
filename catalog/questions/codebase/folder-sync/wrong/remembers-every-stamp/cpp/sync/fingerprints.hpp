// Fingerprints of file content, and what reading them costs.
//
// A snapshot carries each file's fingerprint, but on a real disk working one out means reading the
// whole file, which is what makes a sync slow. So the tool never takes a fingerprint straight from
// a FileEntry: it asks a FingerprintReader, which counts each file it reads.
#pragma once

#include <string>
#include <unordered_map>

#include "snapshot.hpp"

namespace fingerprints {

inline const std::string SOURCE = "source";
inline const std::string TARGET = "target";

// Reads fingerprints for every plan of one tool, and remembers them.
//
// A file is read again only when its line in a newer snapshot has a new size, time or
// fingerprint; a file looked at twice in one plan is read once.
class FingerprintReader {
public:
    int reads = 0;

    void startPlan() {
        reads = 0;
    }

    std::string read(const std::string& side, const FileEntry& entry) {
        std::string key = side + ":" + entry.key + ":" + std::to_string(entry.size) + ":" + std::to_string(entry.mtime) + ":" + entry.fingerprint;
        auto found = known_.find(key);
        if (found != known_.end() && found->second.matches(entry)) return found->second.fingerprint;
        known_.insert_or_assign(key, Seen{entry.size, entry.mtime, entry.fingerprint});
        reads++;
        return entry.fingerprint;
    }

    // Whether a source file and a target file hold the same bytes. Two empty files always do.
    bool sameContent(const FileEntry& mine, const FileEntry& theirs) {
        if (mine.size != theirs.size) return false;
        if (mine.size == 0) return true;
        return read(SOURCE, mine) == read(TARGET, theirs);
    }

private:
    // What a file looked like when it was last read.
    struct Seen {
        long long size;
        long long mtime;
        std::string fingerprint;

        bool matches(const FileEntry& entry) const {
            return size == entry.size && mtime == entry.mtime && fingerprint == entry.fingerprint;
        }
    };

    std::unordered_map<std::string, Seen> known_;  // "side:folded path" -> what was read
};

}  // namespace fingerprints
