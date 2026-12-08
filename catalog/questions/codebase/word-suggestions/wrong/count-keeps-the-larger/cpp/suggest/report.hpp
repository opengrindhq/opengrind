// Text views for the support console. The search box never reads these.
#pragma once

#include <algorithm>
#include <map>
#include <string>
#include <vector>

#include "ranking.hpp"
#include "words.hpp"

namespace report {

constexpr std::size_t WORD_COLUMN = 30;

inline std::string padLeft(const std::string& text, std::size_t width) {
    return text.size() >= width ? text : std::string(width - text.size(), ' ') + text;
}

inline std::string padRight(const std::string& text, std::size_t width) {
    return text.size() >= width ? text : text + std::string(width - text.size(), ' ');
}

// One line per row, numbered from 1, the counts lined up on the right.
inline std::string table(const std::string& title, const std::vector<Match>& rows) {
    if (rows.empty()) return title + ": nothing to show";
    std::size_t width = 1;
    for (const Match& row : rows) width = std::max(width, std::min(WORD_COLUMN, row.word.size()));
    std::string out = title + ":";
    int place = 1;
    for (const Match& row : rows) {
        out += "\n" + padLeft(std::to_string(place++), 3) + ". " + padRight(words::shorten(row.word, WORD_COLUMN), width) + " " +
               padLeft(std::to_string(row.count), 9);
    }
    return out;
}

// How many words fall in each band of counts, so support can see how long the tail is.
inline std::string bands(const std::vector<Match>& matches) {
    struct Band {
        int low;
        int high;  // -1 for no upper end
    };
    const std::vector<Band> bands{{1, 9}, {10, 99}, {100, 999}, {1000, 9999}, {10000, -1}};
    std::vector<int> tally(bands.size(), 0);
    for (const Match& match : matches) {
        for (std::size_t i = 0; i < bands.size(); i++) {
            if (match.count >= bands[i].low && (bands[i].high < 0 || match.count <= bands[i].high)) {
                tally[i]++;
                break;
            }
        }
    }
    std::string out;
    for (std::size_t i = 0; i < bands.size(); i++) {
        std::string label = bands[i].high < 0 ? std::to_string(bands[i].low) + "+"
                                              : std::to_string(bands[i].low) + "-" + std::to_string(bands[i].high);
        if (i > 0) out += "\n";
        out += padLeft(label, 12) + " searches: " + std::to_string(tally[i]) + " words";
    }
    return out;
}

// Words per first character, most first, for watching where the tree grows.
inline std::string byFirstCharacter(const std::vector<Match>& matches) {
    std::map<char, int> tally;
    for (const Match& match : matches) tally[match.word[0]]++;
    std::vector<std::pair<char, int>> order(tally.begin(), tally.end());
    std::sort(order.begin(), order.end(), [](const auto& a, const auto& b) {
        if (a.second != b.second) return a.second > b.second;
        return a.first < b.first;
    });
    std::string out;
    for (const auto& entry : order) {
        if (!out.empty()) out += "\n";
        out += std::string("'") + entry.first + "': " + std::to_string(entry.second);
    }
    return out;
}

}  // namespace report
