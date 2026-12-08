// Event times and days as the shop's pages send them: 2027-3-9 19:30 for a time, 2027-3-9 for a day.
// Both are turned into minutes counted from 1 January 1970, so they can be compared with each other.
#pragma once

#include <cctype>
#include <stdexcept>
#include <string>
#include <vector>

namespace dates {

constexpr long long MINUTES_PER_DAY = 24 * 60;

// A time or a day that can't be read.
struct DateError : std::runtime_error {
    explicit DateError(const std::string& text) : std::runtime_error("can't read " + text) {}
};

inline std::string strip(const std::string& text) {
    std::size_t first = 0, last = text.size();
    while (first < last && std::isspace(static_cast<unsigned char>(text[first]))) first++;
    while (last > first && std::isspace(static_cast<unsigned char>(text[last - 1]))) last--;
    return text.substr(first, last - first);
}

inline std::vector<std::string> words(const std::string& text) {
    std::vector<std::string> out;
    std::size_t i = 0;
    while (i < text.size()) {
        while (i < text.size() && std::isspace(static_cast<unsigned char>(text[i]))) i++;
        std::size_t start = i;
        while (i < text.size() && !std::isspace(static_cast<unsigned char>(text[i]))) i++;
        if (i > start) out.push_back(text.substr(start, i - start));
    }
    return out;
}

inline int number(const std::string& digits, const std::string& text) {
    if (digits.empty() || digits.size() > 9) throw DateError(text);
    int value = 0;
    for (char c : digits) {
        if (c < '0' || c > '9') throw DateError(text);
        value = value * 10 + (c - '0');
    }
    return value;
}

inline bool isLeap(int year) {
    return (year % 4 == 0 && year % 100 != 0) || year % 400 == 0;
}

inline int daysInMonth(int year, int month) {
    static const int days[] = {31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31};
    return month == 2 && isLeap(year) ? 29 : days[month - 1];
}

// Days since 1 January 1970 of a date that is known to exist.
inline long long epochDay(int year, int month, int day) {
    long long y = year - (month <= 2 ? 1 : 0);
    long long era = (y >= 0 ? y : y - 399) / 400;
    long long yoe = y - era * 400;
    long long doy = (153 * (month + (month > 2 ? -3 : 9)) + 2) / 5 + day - 1;
    long long doe = yoe * 365 + yoe / 4 - yoe / 100 + doy;
    return era * 146097 + doe - 719468;
}

// The first minute of the day that text such as 2027-3-31 names.
inline long long parseDay(const std::string& raw) {
    std::string text = strip(raw);
    std::vector<std::string> parts;
    std::size_t from = 0;
    while (true) {
        std::size_t dash = text.find('-', from);
        if (dash == std::string::npos) {
            parts.push_back(text.substr(from));
            break;
        }
        parts.push_back(text.substr(from, dash - from));
        from = dash + 1;
    }
    if (parts.size() != 3) throw DateError(raw);
    int year = number(parts[0], raw), month = number(parts[1], raw), day = number(parts[2], raw);
    if (year < 1 || year > 9999) throw DateError(raw);
    if (month < 1 || month > 12 || day < 1 || day > daysInMonth(year, month)) throw DateError(raw);
    return epochDay(year, month, day) * MINUTES_PER_DAY;
}

// The minute that text such as 2027-3-9 19:30 names, on the same count as parseDay.
inline long long parseTime(const std::string& raw) {
    std::vector<std::string> pieces = words(raw);
    if (pieces.size() != 2) throw DateError(raw);
    const std::string& clock = pieces[1];
    std::size_t colon = clock.find(':');
    if (colon == std::string::npos || colon < 1 || colon > 2 || clock.size() - colon - 1 != 2) throw DateError(raw);
    int hours = number(clock.substr(0, colon), raw), minutes = number(clock.substr(colon + 1), raw);
    if (hours > 23 || minutes > 59) throw DateError(raw);
    return parseDay(pieces[0]) + hours * 60LL + minutes;
}

}  // namespace dates
