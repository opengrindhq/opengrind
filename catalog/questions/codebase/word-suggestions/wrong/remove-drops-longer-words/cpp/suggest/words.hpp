// Which words the service takes, and how what people type is matched against them.
//
// Words come from the search box as people typed them. The service keeps one spelling of each, in
// lower case, so the box always shows the same word however it was first typed.
#pragma once

#include <optional>
#include <string>

namespace words {

constexpr std::size_t MAX_LENGTH = 40;

inline bool isLetterOrDigit(char c) {
    return (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9');
}

inline bool isTyped(char c) { return isLetterOrDigit(c) || c == ' ' || c == '-'; }

inline std::string lower(std::string text) {
    for (char& c : text) {
        if (c >= 'A' && c <= 'Z') c = static_cast<char>(c - 'A' + 'a');
    }
    return text;
}

// The word as the service keeps it, or nothing when text is not a word the service takes.
inline std::optional<std::string> clean(const std::string& text) {
    if (text.empty() || text.size() > MAX_LENGTH || !isLetterOrDigit(text[0])) return std::nullopt;
    for (char c : text) {
        if (!isTyped(c)) return std::nullopt;
    }
    return lower(text);
}

// What has been typed so far, ready to compare with kept words, or nothing when nothing can match it.
inline std::optional<std::string> cleanPrefix(const std::string& text) {
    if (text.size() > MAX_LENGTH) return std::nullopt;
    for (char c : text) {
        if (!isTyped(c)) return std::nullopt;
    }
    return lower(text);
}

// The word cut to fit a column of the support console.
inline std::string shorten(const std::string& word, std::size_t width) {
    if (word.size() <= width) return word;
    return word.substr(0, width - 1) + "~";
}

}  // namespace words
