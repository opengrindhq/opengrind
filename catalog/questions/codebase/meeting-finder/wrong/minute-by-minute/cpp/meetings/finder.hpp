// Finding time that suits a whole group, or enough of it.
#pragma once

#include <algorithm>
#include <cstddef>
#include <limits>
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

// The earliest start in [lo, hi) of a meeting of this many minutes that every person can make and that ends by hi.
inline std::optional<int> earliest(const std::vector<Person*>& persons, int minutes, int lo, int hi) {
    int run = 0;
    for (int t = lo; t < hi; t++) {
        bool everyone = std::all_of(persons.begin(), persons.end(), [t](const Person* person) { return person->nextFree(t) == t; });
        if (everyone) {
            run += 1;
            if (run == minutes) return t - minutes + 1;
        } else {
            run = 0;
        }
    }
    return std::nullopt;
}

// The earliest start in [lo, hi) of a meeting of this many minutes, ending by hi, that at least `need` of the
// persons can make, each of them free for the whole meeting.
//
// A person free from s to e can start the meeting at any minute from s to e - minutes. Those stretches of possible
// starts never overlap for one person, so counting them across people counts who can make a meeting at that start.
inline std::optional<int> earliestQuorum(const std::vector<Person*>& persons, int need, int minutes, int lo, int hi) {
    if (static_cast<std::size_t>(need) > persons.size()) return std::nullopt;
    for (int t = lo; t <= hi - minutes; t++) {
        int able = 0;
        for (const Person* person : persons) {
            if (person->nextFree(t) == t && person->freeUntil(t) - t >= minutes) able += 1;
        }
        if (able >= need) return t;
    }
    return std::nullopt;
}

}  // namespace finder
