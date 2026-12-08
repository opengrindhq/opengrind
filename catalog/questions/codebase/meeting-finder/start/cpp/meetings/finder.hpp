// Finding time that suits a whole group.
#pragma once

#include <optional>
#include <utility>
#include <vector>

#include "intervals.hpp"
#include "person.hpp"

namespace finder {

// The times in [lo, hi) when every one of the persons is working and not busy, in time order.
inline IntervalList groupFree(const std::vector<Person*>& persons, int lo, int hi) {
    IntervalList free;
    bool first = true;
    for (const Person* person : persons) {
        IntervalList theirs = person->free(lo, hi);
        free = first ? std::move(theirs) : intervals::intersect(free, theirs);
        first = false;
        if (free.empty()) return {};
    }
    return free;
}

// The start of the first window that has room for a meeting of this many minutes, if any.
inline std::optional<int> firstFit(const IntervalList& windows, int minutes) {
    for (const Interval& window : windows) {
        if (window.second - window.first > minutes) return window.first;
    }
    return std::nullopt;
}

// The earliest start in [lo, hi) of a meeting of this many minutes that every person can make and that ends by hi.
inline std::optional<int> earliest(const std::vector<Person*>& persons, int minutes, int lo, int hi) {
    return firstFit(groupFree(persons, lo, hi), minutes);
}

}  // namespace finder
