// Small text helpers shared by the parsers.
#pragma once

#include <cctype>
#include <string>
#include <vector>

namespace text {

inline bool isSpace(char c) {
    return std::isspace(static_cast<unsigned char>(c)) != 0;
}

// The text without whitespace at either end.
inline std::string strip(const std::string& s) {
    std::size_t from = 0, to = s.size();
    while (from < to && isSpace(s[from])) from++;
    while (to > from && isSpace(s[to - 1])) to--;
    return s.substr(from, to - from);
}

// The words of the text, split at any run of whitespace.
inline std::vector<std::string> words(const std::string& s) {
    std::vector<std::string> out;
    std::string word;
    for (char c : s) {
        if (isSpace(c)) {
            if (!word.empty()) out.push_back(word);
            word.clear();
        } else {
            word += c;
        }
    }
    if (!word.empty()) out.push_back(word);
    return out;
}

}  // namespace text
