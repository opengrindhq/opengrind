// Plane geometry on the city's map.
//
// A position is a point (x, y): whole metres east and north of the city centre, so west and south
// of it are negative. Every coordinate is an integer, so each test here is exact: cross products and
// areas are integers too. They are worked out in long long, since a product of two coordinates
// does not fit in an int.
#pragma once

#include <algorithm>
#include <climits>
#include <vector>

// The turn from o to a to b: above zero for a left turn, below zero for a right turn, zero when the
// three points are on one line.
inline long long cross(long long ox, long long oy, long long ax, long long ay, long long bx, long long by) {
    return (ax - ox) * (by - oy) - (ay - oy) * (bx - ox);
}

// Whether (px, py) lies on the segment from a to b, both ends included.
inline bool onSegment(long long px, long long py, long long ax, long long ay, long long bx, long long by) {
    if (cross(ax, ay, bx, by, px, py) != 0) return false;
    return std::min(ax, bx) <= px && px <= std::max(ax, bx) && std::min(ay, by) <= py && py <= std::max(ay, by);
}

// Twice the area the corners enclose (shoelace formula). Kept doubled so it stays a whole number.
inline long long twiceArea(const std::vector<std::vector<int>>& corners) {
    long long total = 0;
    std::size_t n = corners.size();
    for (std::size_t i = 0; i < n; i++) {
        const std::vector<int>& previous = corners[(i + n - 1) % n];
        const std::vector<int>& current = corners[i];
        total += static_cast<long long>(previous[0]) * current[1] - static_cast<long long>(current[0]) * previous[1];
    }
    return total;
}

// The smallest upright rectangle around a shape.
struct Box {
    int minX, minY, maxX, maxY;

    static Box around(const std::vector<std::vector<int>>& points) {
        Box box{INT_MAX, INT_MAX, INT_MIN, INT_MIN};
        for (const auto& p : points) {
            box.minX = std::min(box.minX, p[0]);
            box.minY = std::min(box.minY, p[1]);
            box.maxX = std::max(box.maxX, p[0]);
            box.maxY = std::max(box.maxY, p[1]);
        }
        return box;
    }

    long long width() const { return static_cast<long long>(maxX) - minX; }
    long long height() const { return static_cast<long long>(maxY) - minY; }

    bool contains(int x, int y) const { return minX <= x && x <= maxX && minY <= y && y <= maxY; }

    bool overlaps(const Box& other) const {
        return !(other.minX > maxX || other.maxX < minX || other.minY > maxY || other.maxY < minY);
    }
};
