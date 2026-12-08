// The nightly word file: every word and its count, so a restarted service starts where it left off.
//
// One word per line, its count first and a tab between them. Lines that start with # are notes, and
// blank lines are skipped.
//
//     # words 2
//     30<tab>rainbow
//     12<tab>rain
#pragma once

#include <set>
#include <stdexcept>
#include <string>
#include <vector>

#include "ranking.hpp"
#include "words.hpp"

namespace wordfile {

class WordFileError : public std::invalid_argument {
public:
    WordFileError(int line, const std::string& reason) : std::invalid_argument("line " + std::to_string(line) + ": " + reason), line(line) {}
    int line;
};

// The words and counts in a word file, in file order. Throws WordFileError on a damaged line.
inline std::vector<Match> read(const std::string& text) {
    std::vector<Match> pairs;
    std::set<std::string> seen;
    int number = 0;
    std::size_t from = 0;
    while (from <= text.size()) {
        number++;
        std::size_t end = text.find('\n', from);
        if (end == std::string::npos) end = text.size();
        std::string line = text.substr(from, end - from);
        from = end + 1;
        if (!line.empty() && line.back() == '\r') line.pop_back();
        if (line.empty() || line[0] == '#') continue;
        std::size_t tab = line.find('\t');
        if (tab == std::string::npos) throw WordFileError(number, "no tab between the count and the word");
        std::string countText = line.substr(0, tab);
        long long count = 0;
        bool digits = !countText.empty();
        for (char c : countText) {
            if (c < '0' || c > '9') digits = false;
        }
        if (digits && countText.size() <= 18) {
            count = std::stoll(countText);
            if (count > 2147483647LL) count = 0;  // too big for a count
        }
        if (count == 0) throw WordFileError(number, "bad count '" + countText + "'");
        std::string wordText = line.substr(tab + 1);
        auto word = words::clean(wordText);
        if (!word) throw WordFileError(number, "bad word '" + wordText + "'");
        if (!seen.insert(*word).second) throw WordFileError(number, "'" + *word + "' is listed twice");
        pairs.push_back({*word, static_cast<int>(count)});
    }
    return pairs;
}

// A word file holding matches, most searched first.
inline std::string write(const std::vector<Match>& matches) {
    std::string out = "# words " + std::to_string(matches.size()) + "\n";
    for (const Match& match : matches) out += std::to_string(match.count) + "\t" + match.word + "\n";
    return out;
}

}  // namespace wordfile
