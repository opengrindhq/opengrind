// Saving the board as text and reading it back, for the nightly backup.
//
// The first line names the format and holds how many submissions the log had numbered, so numbering
// carries on after a restore. Then one line per player, best first: id, best score, and the number
// of the submission that set it.
#pragma once

#include <set>
#include <sstream>
#include <stdexcept>
#include <string>
#include <vector>

#include "entry.hpp"
#include "names.hpp"
#include "standings.hpp"

namespace snapshot {

constexpr const char* HEADER = "leaderboard-v1";

struct SnapshotError : std::runtime_error {
    using std::runtime_error::runtime_error;
};

struct Saved {
    std::vector<Entry> entries;
    long long submissions;
};

inline std::string write(const Order& entries, long long submissions) {
    std::string text = std::string(HEADER) + " " + std::to_string(submissions) + "\n";
    for (const Entry* entry : entries.slice(0, entries.size())) text += entry->name + " " + std::to_string(entry->score) + " " + std::to_string(entry->reached) + "\n";
    return text;
}

inline std::vector<std::string> words(const std::string& line) {
    std::istringstream in(line);
    std::vector<std::string> out;
    for (std::string w; in >> w;) out.push_back(w);
    return out;
}

inline bool isInteger(const std::string& s) {
    std::size_t i = (!s.empty() && (s[0] == '+' || s[0] == '-')) ? 1 : 0;
    if (i == s.size()) return false;
    for (; i < s.size(); i++) if (s[i] < '0' || s[i] > '9') return false;
    return true;
}

// Reads a snapshot. Throws SnapshotError on anything it doesn't recognise.
inline Saved read(const std::string& text) {
    std::vector<std::string> lines;
    std::istringstream in(text);
    for (std::string line; std::getline(in, line);) {
        if (!line.empty() && line.back() == '\r') line.pop_back();
        lines.push_back(line);
    }
    std::vector<std::string> head = lines.empty() ? std::vector<std::string>{} : words(lines[0]);
    bool digits = head.size() == 2 && !head[1].empty() && head[1].find_first_not_of("0123456789") == std::string::npos;
    if (head.size() != 2 || head[0] != HEADER || !digits || head[1].size() > 18) throw SnapshotError("not a leaderboard snapshot");
    long long submissions = std::stoll(head[1]);
    Saved saved{{}, submissions};
    std::set<std::string> seen;
    for (std::size_t i = 1; i < lines.size(); i++) {
        std::string number = std::to_string(i + 1);
        std::vector<std::string> parts = words(lines[i]);
        if (parts.empty()) continue;
        if (parts.size() != 3) throw SnapshotError("line " + number + ": expected an id, a score and a number");
        if (!names::isValid(parts[0]) || !seen.insert(parts[0]).second) throw SnapshotError("line " + number + ": bad or repeated id " + parts[0]);
        if (!isInteger(parts[1]) || !isInteger(parts[2]) || parts[1].size() > 18 || parts[2].size() > 18) {
            throw SnapshotError("line " + number + ": the score and number must be integers");
        }
        long long score = std::stoll(parts[1]);
        long long reached = std::stoll(parts[2]);
        if (!isValidScore(score) || reached <= 0 || reached > submissions) throw SnapshotError("line " + number + ": score or number out of range");
        saved.entries.emplace_back(parts[0], static_cast<int>(score), reached);
    }
    return saved;
}

}  // namespace snapshot
