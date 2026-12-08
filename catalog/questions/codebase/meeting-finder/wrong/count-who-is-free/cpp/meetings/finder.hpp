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
//
// It jumps instead of stepping: everyone's next free minute, then the first minute any of them stops being free.
// Each jump passes at least one busy time or the end of someone's working day.
inline std::optional<int> earliest(const std::vector<Person*>& persons, int minutes, int lo, int hi) {
    int t = lo;
    while (t + minutes <= hi) {
        bool settled = false;
        while (!settled && t + minutes <= hi) {
            settled = true;
            for (const Person* person : persons) {
                int moved = person->nextFree(t);
                if (moved != t) {
                    t = moved;
                    settled = false;
                }
            }
        }
        if (t + minutes > hi) return std::nullopt;
        int end = std::numeric_limits<int>::max();
        for (const Person* person : persons) end = std::min(end, person->freeUntil(t));
        if (end - t >= minutes) return t;
        t = end;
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
    std::vector<std::pair<int, int>> steps;  // (minute, +1 when a stretch of starts opens, -1 when it closes)
    for (const Person* person : persons) {
        for (const Interval& window : person->free(lo, hi)) {
            steps.emplace_back(window.first, 1);
            steps.emplace_back(window.second, -1);
        }
    }
    std::sort(steps.begin(), steps.end());
    int count = 0;
    std::optional<int> runStart;
    std::size_t k = 0;
    while (k < steps.size()) {
        int time = steps[k].first;
        if (runStart && time - *runStart >= minutes) return runStart;
        while (k < steps.size() && steps[k].first == time) count += steps[k++].second;
        if (count >= need) {
            if (!runStart) runStart = time;
        } else {
            runStart.reset();
        }
    }
    return std::nullopt;
}

}  // namespace finder
