// Reading the calendar exports people upload: one busy time to a line.
#pragma once

#include <cstddef>
#include <sstream>
#include <stdexcept>
#include <string>
#include <utility>
#include <vector>

#include "clock.hpp"

namespace exports {

namespace detail {

// Lines split on \n, \r\n or a lone \r.
inline std::vector<std::string> splitLines(const std::string& text) {
    std::vector<std::string> lines;
    std::string current;
    for (std::size_t i = 0; i < text.size(); i++) {
        char c = text[i];
        if (c == '\r' || c == '\n') {
            if (c == '\r' && i + 1 < text.size() && text[i + 1] == '\n') i++;
            lines.push_back(current);
            current.clear();
        } else {
            current += c;
        }
    }
    if (!current.empty()) lines.push_back(current);
    return lines;
}

inline std::vector<std::string> splitWords(const std::string& line) {
    std::istringstream in(line);
    std::vector<std::string> words;
    for (std::string word; in >> word;) words.push_back(word);
    return words;
}

inline bool isDate(const std::string& word) {
    return clk::detail::digitsAt(word, 0, 4) && word.size() == 10 && word[4] == '-' && clk::detail::digitsAt(word, 5, 2) &&
           word[7] == '-' && clk::detail::digitsAt(word, 8, 2);
}

}  // namespace detail

// The busy times in an export, as (start, end) pairs of minutes, in the order of the lines.
//
// A line is a start, the word "to", an end, and then an optional title:
//
//     2026-03-02 10:00 to 2026-03-02 11:00 Design review
//     2026-03-02 14:00 to 15:30 Interviews
//
// An end written without a date is on the start's date. Blank lines, and lines whose first character other than
// a space is '#', are skipped.
inline std::vector<std::pair<int, int>> readExport(const std::string& text) {
    std::vector<std::pair<int, int>> out;
    int number = 0;
    for (const std::string& raw : detail::splitLines(text)) {
        number += 1;
        std::string line = clk::strip(raw);
        if (line.empty() || line[0] == '#') continue;
        std::vector<std::string> parts = detail::splitWords(line);
        if (parts.size() < 4 || parts[2] != "to") {
            throw std::invalid_argument("line " + std::to_string(number) + " is not a busy time: " + line);
        }
        int start = clk::parseTime(parts[0] + " " + parts[1]);
        int end;
        if (detail::isDate(parts[3])) {
            if (parts.size() < 5) throw std::invalid_argument("line " + std::to_string(number) + " has no end time: " + line);
            end = clk::parseTime(parts[3] + " " + parts[4]);
        } else {
            end = clk::parseTime(parts[0] + " " + parts[3]);
        }
        out.emplace_back(start, end);
    }
    return out;
}

}  // namespace exports
