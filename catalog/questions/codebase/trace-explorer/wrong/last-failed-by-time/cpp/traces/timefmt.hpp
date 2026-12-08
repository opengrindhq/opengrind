// Clock times as the logs write them, such as 09:30:01.250, and durations for people to read.
// Times are kept as whole milliseconds since midnight: all logs share one time zone and a request
// never runs across midnight, so there is no date to carry.
#pragma once

#include <cstdio>
#include <stdexcept>
#include <string>
#include <vector>

constexpr int MS_PER_SECOND = 1000;
constexpr int MS_PER_MINUTE = 60 * MS_PER_SECOND;
constexpr int MS_PER_HOUR = 60 * MS_PER_MINUTE;

namespace timefmt {

inline int wholeNumber(const std::string& text, const std::string& whole) {
    if (text.empty() || text.size() > 9) throw std::invalid_argument("not a time: " + whole);
    int value = 0;
    for (char c : text) {
        if (c < '0' || c > '9') throw std::invalid_argument("not a time: " + whole);
        value = value * 10 + (c - '0');
    }
    return value;
}

// "09:30:01.250" as milliseconds since midnight. The part after the point may be left out.
inline int parseTime(const std::string& text) {
    std::size_t point = text.find('.');
    std::string clock = point == std::string::npos ? text : text.substr(0, point);
    std::string fraction = point == std::string::npos ? "" : text.substr(point + 1);
    std::vector<std::string> parts;
    std::size_t from = 0;
    while (true) {
        std::size_t colon = clock.find(':', from);
        if (colon == std::string::npos) {
            parts.push_back(clock.substr(from));
            break;
        }
        parts.push_back(clock.substr(from, colon - from));
        from = colon + 1;
    }
    if (parts.size() != 3) throw std::invalid_argument("not a time: " + text);
    int hours = wholeNumber(parts[0], text);
    int minutes = wholeNumber(parts[1], text);
    int seconds = wholeNumber(parts[2], text);
    if (hours >= 24 || minutes >= 60 || seconds >= 60) throw std::invalid_argument("not a time: " + text);
    int millis = fraction.empty() ? 0 : wholeNumber((fraction + "00").substr(0, 3), text);
    return hours * MS_PER_HOUR + minutes * MS_PER_MINUTE + seconds * MS_PER_SECOND + millis;
}

// Milliseconds since midnight as 09:30:01.250.
inline std::string format(int ms) {
    char buffer[32];
    std::snprintf(buffer, sizeof buffer, "%02d:%02d:%02d.%03d", ms / MS_PER_HOUR, ms % MS_PER_HOUR / MS_PER_MINUTE,
                  ms % MS_PER_MINUTE / MS_PER_SECOND, ms % MS_PER_SECOND);
    return buffer;
}

// 65 as "65ms", 1250 as "1.250s".
inline std::string formatDuration(int ms) {
    if (ms < MS_PER_SECOND) return std::to_string(ms) + "ms";
    char buffer[32];
    std::snprintf(buffer, sizeof buffer, "%d.%03ds", ms / MS_PER_SECOND, ms % MS_PER_SECOND);
    return buffer;
}

}  // namespace timefmt
