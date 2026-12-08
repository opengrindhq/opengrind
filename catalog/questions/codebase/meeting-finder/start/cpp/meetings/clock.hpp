// Times as the scheduler keeps them: whole minutes counted from 2000-01-01 00:00.
//
// Everything is in the company's one time zone, which has no clock changes, so a day is always 1440 minutes.
#pragma once

#include <cstddef>
#include <cstdio>
#include <stdexcept>
#include <string>

namespace clk {

constexpr int kMinutesPerDay = 24 * 60;

// Division and remainder that round down, so times before the epoch still land in the right day.
inline int floorDiv(int a, int b) {
    int q = a / b;
    return (a % b != 0 && (a < 0) != (b < 0)) ? q - 1 : q;
}

inline int floorMod(int a, int b) {
    return a - floorDiv(a, b) * b;
}

inline std::string strip(const std::string& text) {
    const char* space = " \t\n\v\f\r";
    std::size_t first = text.find_first_not_of(space);
    if (first == std::string::npos) return "";
    return text.substr(first, text.find_last_not_of(space) - first + 1);
}

namespace detail {

// Days since 1970-01-01 for a calendar date, and back.
inline long long daysFromCivil(int year, int month, int day) {
    year -= month <= 2 ? 1 : 0;
    long long era = (year >= 0 ? year : year - 399) / 400;
    long long yearOfEra = year - era * 400;
    long long dayOfYear = (153 * (month + (month > 2 ? -3 : 9)) + 2) / 5 + day - 1;
    long long dayOfEra = yearOfEra * 365 + yearOfEra / 4 - yearOfEra / 100 + dayOfYear;
    return era * 146097 + dayOfEra - 719468;
}

inline void civilFromDays(long long days, int& year, int& month, int& day) {
    days += 719468;
    long long era = (days >= 0 ? days : days - 146096) / 146097;
    long long dayOfEra = days - era * 146097;
    long long yearOfEra = (dayOfEra - dayOfEra / 1460 + dayOfEra / 36524 - dayOfEra / 146096) / 365;
    long long dayOfYear = dayOfEra - (365 * yearOfEra + yearOfEra / 4 - yearOfEra / 100);
    long long shifted = (5 * dayOfYear + 2) / 153;
    day = static_cast<int>(dayOfYear - (153 * shifted + 2) / 5 + 1);
    month = static_cast<int>(shifted < 10 ? shifted + 3 : shifted - 9);
    year = static_cast<int>(yearOfEra + era * 400) + (month <= 2 ? 1 : 0);
}

inline bool isLeap(int year) {
    return year % 4 == 0 && (year % 100 != 0 || year % 400 == 0);
}

inline int daysInMonth(int year, int month) {
    static const int lengths[] = {31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31};
    return month == 2 && isLeap(year) ? 29 : lengths[month - 1];
}

// True when `count` characters from `from` are all digits.
inline bool digitsAt(const std::string& s, std::size_t from, std::size_t count) {
    if (from + count > s.size()) return false;
    for (std::size_t i = from; i < from + count; i++) {
        if (s[i] < '0' || s[i] > '9') return false;
    }
    return true;
}

inline int numberAt(const std::string& s, std::size_t from, std::size_t count) {
    int value = 0;
    for (std::size_t i = from; i < from + count; i++) value = value * 10 + (s[i] - '0');
    return value;
}

inline const long long kEpochDay = daysFromCivil(2000, 1, 1);

}  // namespace detail

// "2026-03-02 09:30" as minutes since the epoch.
inline int parseTime(const std::string& text) {
    std::string s = strip(text);
    bool shaped = s.size() == 16 && detail::digitsAt(s, 0, 4) && s[4] == '-' && detail::digitsAt(s, 5, 2) && s[7] == '-' &&
                  detail::digitsAt(s, 8, 2) && s[10] == ' ' && detail::digitsAt(s, 11, 2) && s[13] == ':' && detail::digitsAt(s, 14, 2);
    if (!shaped) throw std::invalid_argument("not a time: " + text);
    int year = detail::numberAt(s, 0, 4), month = detail::numberAt(s, 5, 2), day = detail::numberAt(s, 8, 2);
    int hour = detail::numberAt(s, 11, 2), minute = detail::numberAt(s, 14, 2);
    if (hour > 23 || minute > 59) throw std::invalid_argument("not a time: " + text);
    if (year < 1 || month < 1 || month > 12 || day < 1 || day > detail::daysInMonth(year, month)) {
        throw std::invalid_argument("not a time: " + text);
    }
    long long days = detail::daysFromCivil(year, month, day) - detail::kEpochDay;
    return static_cast<int>(days) * kMinutesPerDay + hour * 60 + minute;
}

// Minutes since the epoch as "2026-03-02 09:30".
inline std::string formatTime(int minutes) {
    int days = floorDiv(minutes, kMinutesPerDay), rest = floorMod(minutes, kMinutesPerDay);
    int year, month, day;
    detail::civilFromDays(detail::kEpochDay + days, year, month, day);
    char buffer[32];
    std::snprintf(buffer, sizeof buffer, "%04d-%02d-%02d %02d:%02d", year, month, day, rest / 60, rest % 60);
    return buffer;
}

// "17:30" as minutes after midnight.
inline int parseHour(const std::string& text) {
    std::string s = strip(text);
    if (s.size() != 5 || !detail::digitsAt(s, 0, 2) || s[2] != ':' || !detail::digitsAt(s, 3, 2)) {
        throw std::invalid_argument("not a time of day: " + text);
    }
    int hour = detail::numberAt(s, 0, 2), minute = detail::numberAt(s, 3, 2);
    if (hour > 23 || minute > 59) throw std::invalid_argument("not a time of day: " + text);
    return hour * 60 + minute;
}

// A stretch of time as the API shows it: "2026-03-02 09:00 to 2026-03-02 10:30".
inline std::string formatSlot(int start, int end) {
    return formatTime(start) + " to " + formatTime(end);
}

}  // namespace clk
