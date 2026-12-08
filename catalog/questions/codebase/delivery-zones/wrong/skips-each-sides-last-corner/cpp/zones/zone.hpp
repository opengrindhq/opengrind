// One delivery zone: a part of the city drawn as a polygon, with an id.
//
// The corners go around the zone in order, and each corner is joined to the next by a straight side.
// The sides never cross each other. A point on a side, or on a corner, is in the zone: a kitchen
// delivers to both sides of the street that bounds it.
#pragma once

#include <cmath>
#include <cstdlib>
#include <string>
#include <vector>

#include "geometry.hpp"

class Zone {
public:
    struct Side {
        int ax, ay, bx, by;
    };

    std::string id;
    std::vector<std::vector<int>> corners;
    std::vector<Side> sides;
    Box box;
    long long size;  // twice the area, in square metres

    Zone(std::string zoneId, std::vector<std::vector<int>> zoneCorners)
        : id(std::move(zoneId)), corners(std::move(zoneCorners)), box(Box::around(corners)) {
        for (std::size_t i = 0; i < corners.size(); i++) {
            const auto& a = corners[i];
            const auto& b = corners[(i + 1) % corners.size()];
            sides.push_back({a[0], a[1], b[0], b[1]});
        }
        size = std::llabs(twiceArea(corners));
    }

    double areaKm2() const { return static_cast<double>(size) / 2.0 / 1000000; }

    // Whether the point (x, y) is in the zone, its border included.
    bool contains(int x, int y) const {
        if (!box.contains(x, y)) return false;
        if (onBorder(x, y)) return true;
        return crossings(x, y) % 2 == 1;
    }

    bool onBorder(int x, int y) const {
        for (const Side& s : sides) {
            if (onSegment(x, y, s.ax, s.ay, s.bx, s.by)) return true;
        }
        return false;
    }

    // How many sides a ray from (x, y) toward larger x passes through. A point that is not on the
    // border is inside when that number is odd.
    int crossings(int x, int y) const {
        int count = 0;
        for (const Side& s : sides) {
            if (s.ay == s.by) continue;
            if (std::min(s.ay, s.by) <= y && y <= std::max(s.ay, s.by) && y != s.by) {
                double at = s.ax + static_cast<double>(static_cast<long long>(y - s.ay) * (s.bx - s.ax)) / (s.by - s.ay);
                if (at > x) count++;
            }
        }
        return count;
    }
};
