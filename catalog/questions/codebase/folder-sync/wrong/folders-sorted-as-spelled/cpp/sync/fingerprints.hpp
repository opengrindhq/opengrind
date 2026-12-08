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

// Reads fingerprints for one plan. A file looked at twice is read once.
class FingerprintReader {
public:
    int reads = 0;

    std::string read(const std::string& side, const FileEntry& entry) {
        std::string key = side + ":" + entry.key;
        auto found = known_.find(key);
        if (found == known_.end()) {
            found = known_.emplace(key, entry.fingerprint).first;
            reads++;
        }
        return found->second;
    }

    // Whether a source file and a target file hold the same bytes. Two empty files always do.
    bool sameContent(const FileEntry& mine, const FileEntry& theirs) {
        if (mine.size != theirs.size) return false;
        if (mine.size == 0) return true;
        return read(SOURCE, mine) == read(TARGET, theirs);
    }

private:
    std::unordered_map<std::string, std::string> known_;  // "side:folded path" -> fingerprint
};

}  // namespace fingerprints
