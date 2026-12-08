// Days as the warehouse writes them: YYYY-MM-DD, such as 2027-03-09.
//
// Written with the zeros, two days sort as text in calendar order.
#pragma once

#include <string>

namespace days {

inline bool digits(const std::string& text) {
    for (char c : text) {
        if (c < '0' || c > '9') return false;
    }
    return true;
}

inline int daysInMonth(int year, int month) {
    if (month == 2) return year % 4 == 0 && (year % 100 != 0 || year % 400 == 0) ? 29 : 28;
    return month == 4 || month == 6 || month == 9 || month == 11 ? 30 : 31;
}

// Whether the text is a real day written YYYY-MM-DD.
inline bool isDay(const std::string& text) {
    if (text.size() != 10 || text[4] != '-' || text[7] != '-') return false;
    std::string year = text.substr(0, 4), month = text.substr(5, 2), day = text.substr(8);
    if (!digits(year) || !digits(month) || !digits(day)) return false;
    int m = std::stoi(month), d = std::stoi(day);
    return 1 <= m && m <= 12 && 1 <= d && d <= daysInMonth(std::stoi(year), m);
}

}  // namespace days
