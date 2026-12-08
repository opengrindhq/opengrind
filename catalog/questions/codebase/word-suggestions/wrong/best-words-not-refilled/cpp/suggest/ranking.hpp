// The order the search box shows matching words in.
#pragma once

#include <algorithm>
#include <string>
#include <vector>

// A word that matches what was typed, with how many times it has been searched.
struct Match {
    std::string word;
    int count;
};

namespace ranking {

constexpr std::size_t MAX_SUGGESTIONS = 10;  // the box has room for ten lines

// The box's order: the most searched first, and alphabetical among equal counts.
inline bool before(const Match& a, const Match& b) {
    if (a.count != b.count) return a.count > b.count;
    return a.word < b.word;
}

// The matches in the box's order.
inline std::vector<Match> ranked(std::vector<Match> matches) {
    std::sort(matches.begin(), matches.end(), before);
    return matches;
}

// The words of the first k matches in the box's order, at most MAX_SUGGESTIONS of them.
inline std::vector<std::string> best(const std::vector<Match>& matches, int k) {
    std::vector<std::string> words;
    if (k <= 0) return words;
    std::size_t limit = std::min<std::size_t>(k, MAX_SUGGESTIONS);
    for (const Match& match : ranked(matches)) {
        if (words.size() == limit) break;
        words.push_back(match.word);
    }
    return words;
}

}  // namespace ranking
