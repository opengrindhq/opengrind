// Turns the text of one log file into spans.
//
// Each line is one span, its fields split by spaces:
//     trace span parent service start end status
// for example
//     r1 s2 s1 payments 09:30:00.030 09:30:00.075 ok
// The parent of a root span is written as "-". The status is "ok" or "error". Blank lines are
// skipped, and a line may end in \r\n when the log was written on another system.
#pragma once

#include <cctype>
#include <stdexcept>
#include <string>
#include <vector>

#include "span.hpp"
#include "timefmt.hpp"

namespace reader {

constexpr int FIELDS = 7;

struct LogFormatError : std::invalid_argument {
    int number;

    LogFormatError(int number, const std::string& line, const std::string& problem)
        : std::invalid_argument("line " + std::to_string(number) + ": " + problem + ": \"" + line + "\""),
          number(number) {}
};

inline bool isSpace(char c) { return std::isspace(static_cast<unsigned char>(c)) != 0; }

inline std::string strip(const std::string& text) {
    std::size_t from = 0;
    std::size_t to = text.size();
    while (from < to && isSpace(text[from])) from++;
    while (to > from && isSpace(text[to - 1])) to--;
    return text.substr(from, to - from);
}

inline std::vector<std::string> splitWords(const std::string& line) {
    std::vector<std::string> words;
    std::size_t i = 0;
    while (i < line.size()) {
        while (i < line.size() && isSpace(line[i])) i++;
        std::size_t from = i;
        while (i < line.size() && !isSpace(line[i])) i++;
        if (i > from) words.push_back(line.substr(from, i - from));
    }
    return words;
}

inline Span parseLine(const std::string& line, int number) {
    std::vector<std::string> fields = splitWords(line);
    if (static_cast<int>(fields.size()) != FIELDS) {
        throw LogFormatError(number, line,
                             "expected " + std::to_string(FIELDS) + " fields, found " + std::to_string(fields.size()));
    }
    const std::string& status = fields[6];
    if (status != "ok" && status != "error") throw LogFormatError(number, line, "unknown status \"" + status + "\"");
    int started;
    int ended;
    try {
        started = timefmt::parseTime(fields[4]);
        ended = timefmt::parseTime(fields[5]);
    } catch (const std::invalid_argument& e) {
        throw LogFormatError(number, line, e.what());
    }
    return Span(fields[0], fields[1], fields[2], fields[3], started, ended, status == "ok");
}

// The spans of one log file, in the order they were written.
inline std::vector<Span> readSpans(const std::string& text) {
    std::vector<Span> spans;
    int number = 0;
    std::size_t pos = 0;
    while (true) {
        std::size_t cut = text.find('\n', pos);
        if (cut == std::string::npos) {
            if (pos >= text.size()) break;
            cut = text.size();
        }
        number++;
        std::string line = strip(text.substr(pos, cut - pos));
        pos = cut + 1;
        if (!line.empty()) spans.push_back(parseLine(line, number));
    }
    return spans;
}

}  // namespace reader
