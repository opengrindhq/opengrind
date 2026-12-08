// Reads the zone file the operations team's map tool exports.
//
// One zone per line: its id, then its corners as x,y pairs in kilometres, split by spaces:
//
//     old-town   0,0 0.8,0 0.8,0.6 0,0.6
//     harbour    1.25,-0.4 2.5,-0.4 2.5,0.75
//
// A coordinate has at most three places after the point, since the map is kept in whole metres.
// Blank lines and lines starting with '#' are skipped.
#pragma once

#include <cctype>
#include <sstream>
#include <string>
#include <vector>

#include "checks.hpp"

namespace mapfile {

struct Entry {
    std::string zone;
    std::vector<std::vector<int>> corners;
};

inline bool allDigits(const std::string& s) {
    if (s.empty()) return false;
    for (char c : s) {
        if (c < '0' || c > '9') return false;
    }
    return true;
}

// A coordinate in kilometres, such as "-1.25", as whole metres: -1250.
inline int metres(const std::string& text) {
    std::size_t at = 0;
    bool negative = false;
    if (at < text.size() && (text[at] == '+' || text[at] == '-')) negative = text[at++] == '-';
    std::size_t dot = text.find('.', at);
    std::string whole = text.substr(at, dot == std::string::npos ? std::string::npos : dot - at);
    std::string fraction = dot == std::string::npos ? "" : text.substr(dot + 1);
    if (!allDigits(whole) || whole.size() > 9 || (dot != std::string::npos && (!allDigits(fraction) || fraction.size() > 3))) {
        throw ZoneError("not a coordinate: " + text);
    }
    while (fraction.size() < 3) fraction += '0';
    int value = std::stoi(whole) * 1000 + std::stoi(fraction);
    return negative ? -value : value;
}

inline std::string strip(const std::string& s) {
    std::size_t from = 0, to = s.size();
    while (from < to && std::isspace(static_cast<unsigned char>(s[from]))) from++;
    while (to > from && std::isspace(static_cast<unsigned char>(s[to - 1]))) to--;
    return s.substr(from, to - from);
}

// The zones in the order the file lists them, corners as {x, y} in metres.
inline std::vector<Entry> readZones(const std::string& text) {
    std::vector<Entry> zones;
    std::istringstream lines(text);
    std::string raw;
    int number = 0;
    while (std::getline(lines, raw)) {
        number++;
        std::string line = strip(raw);
        if (line.empty() || line[0] == '#') continue;
        std::istringstream fields(line);
        Entry entry;
        fields >> entry.zone;
        std::string pair;
        while (fields >> pair) {
            std::size_t comma = pair.find(',');
            if (comma == std::string::npos) {
                throw ZoneError("line " + std::to_string(number) + ": a corner is x,y, not " + pair);
            }
            try {
                entry.corners.push_back({metres(pair.substr(0, comma)), metres(pair.substr(comma + 1))});
            } catch (const ZoneError& e) {
                throw ZoneError("line " + std::to_string(number) + ": " + e.what());
            }
        }
        zones.push_back(std::move(entry));
    }
    return zones;
}

}  // namespace mapfile
