// Lists of intervals of time.
//
// An interval is a pair of minutes. It holds start and every minute up to end, but not end itself, so
// {600, 660} is 10:00 to 11:00 and 11:00 is outside it. Lists are kept in time order.
#pragma once

#include <algorithm>
#include <cstddef>
#include <utility>
#include <vector>

using Interval = std::pair<int, int>;
using IntervalList = std::vector<Interval>;

namespace intervals {

// The same minutes as the given intervals, in time order, with overlapping and touching intervals joined.
inline IntervalList merge(IntervalList list) {
    std::sort(list.begin(), list.end());
    IntervalList out;
    for (const Interval& interval : list) {
        if (!out.empty() && interval.first <= out.back().second) {
            out.back().second = std::max(out.back().second, interval.second);
        } else {
            out.push_back(interval);
        }
    }
    return out;
}

// The parts of the windows that no busy interval covers.
//
// Both lists are in time order, and busy is merged: no two of its intervals overlap or touch.
inline IntervalList subtract(const IntervalList& windows, const IntervalList& busy) {
    IntervalList out;
    std::size_t first = 0;
    for (const Interval& window : windows) {
        while (first < busy.size() && busy[first].second <= window.first) first++;
        int cursor = window.first;
        for (std::size_t i = first; i < busy.size() && busy[i].first < window.second; i++) {
            if (busy[i].first > cursor) out.emplace_back(cursor, busy[i].first);
            cursor = std::max(cursor, busy[i].second);
        }
        if (cursor < window.second) out.emplace_back(cursor, window.second);
    }
    return out;
}

// The minutes that are in both lists. Neither list overlaps itself.
inline IntervalList intersect(const IntervalList& a, const IntervalList& b) {
    IntervalList out;
    std::size_t i = 0, j = 0;
    while (i < a.size() && j < b.size()) {
        int start = std::max(a[i].first, b[j].first);
        int end = std::min(a[i].second, b[j].second);
        if (start < end) {
            out.emplace_back(start, end);
            i++;
        } else if (a[i].second <= b[j].second) {
            i++;
        } else {
            j++;
        }
    }
    return out;
}

}  // namespace intervals
