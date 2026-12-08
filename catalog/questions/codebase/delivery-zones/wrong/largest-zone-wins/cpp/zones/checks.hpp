// What a zone has to look like before the service takes it.
//
// Zones come from the operations team's map tool, which has sent half-drawn shapes before. A zone
// that fails a check is turned away with a ZoneError, and the zones already known stay as they were.
#pragma once

#include <cstdlib>
#include <memory>
#include <stdexcept>
#include <string>
#include <unordered_map>
#include <vector>

#include "geometry.hpp"

struct ZoneError : std::invalid_argument {
    using std::invalid_argument::invalid_argument;
};

namespace checks {

constexpr int LIMIT = 1000000;  // metres from the centre, in any direction

// Lowercase letters and digits, in groups joined by single hyphens.
inline bool isZoneId(const std::string& id) {
    if (id.empty() || id.front() == '-' || id.back() == '-') return false;
    for (std::size_t i = 0; i < id.size(); i++) {
        char c = id[i];
        bool word = (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9');
        if (!word && !(c == '-' && id[i - 1] != '-')) return false;
    }
    return true;
}

inline bool same(const std::vector<int>& a, const std::vector<int>& b) {
    return a[0] == b[0] && a[1] == b[1];
}

// Throws ZoneError when the zone can't be taken. `known` holds the ids already in use.
template <typename Known>
void checkZone(const std::string& id, const std::vector<std::vector<int>>& corners, const Known& known) {
    if (!isZoneId(id)) throw ZoneError("not a zone id: " + id);
    if (known.count(id) > 0) throw ZoneError("zone " + id + " already exists");
    if (corners.size() < 3) {
        throw ZoneError("zone " + id + " has " + std::to_string(corners.size()) + " corners; it needs at least 3");
    }
    for (const auto& corner : corners) {
        if (corner.size() != 2) throw ZoneError("zone " + id + ": a corner is two integers");
        if (std::abs(corner[0]) > LIMIT || std::abs(corner[1]) > LIMIT) {
            throw ZoneError("zone " + id + ": a corner is outside the map");
        }
    }
    for (std::size_t i = 0; i + 1 < corners.size(); i++) {
        if (same(corners[i], corners[i + 1])) throw ZoneError("zone " + id + ": a corner twice in a row");
    }
    if (same(corners.front(), corners.back())) throw ZoneError("zone " + id + ": the first corner is repeated at the end");
    if (twiceArea(corners) == 0) throw ZoneError("zone " + id + " encloses nothing");
}

}  // namespace checks
