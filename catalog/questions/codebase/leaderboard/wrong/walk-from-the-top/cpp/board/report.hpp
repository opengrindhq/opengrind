// Text views of the board for the support console. The game never reads these.
#pragma once

#include <iomanip>
#include <memory>
#include <sstream>
#include <string>
#include <vector>

#include "entry.hpp"
#include "log.hpp"
#include "names.hpp"

namespace report {

// One line per entry, lined up in columns: place, id, score.
inline std::string table(const std::vector<const Entry*>& entries, long long firstPlace = 1) {
    std::ostringstream out;
    for (std::size_t offset = 0; offset < entries.size(); offset++) {
        if (offset > 0) out << '\n';
        out << std::setw(7) << (firstPlace + static_cast<long long>(offset)) << ". " << std::left << std::setw(12)
            << names::shorten(entries[offset]->name) << std::right << ' ' << std::setw(11) << entries[offset]->score;
    }
    return out.str();
}

// A player's latest submissions, newest first, each marked kept or not.
inline std::string history(const std::string& player, const std::vector<std::shared_ptr<Submission>>& submissions) {
    if (submissions.empty()) return player + ": no submissions";
    std::string text = player + ":";
    for (const auto& submission : submissions) text += "\n  " + submission->describe();
    return text;
}

}  // namespace report
