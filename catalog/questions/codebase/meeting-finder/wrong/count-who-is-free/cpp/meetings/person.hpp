// One person's calendar: their working hours and the times they're busy.
#pragma once

#include <algorithm>
#include <cstddef>
#include <string>
#include <utility>
#include <vector>

#include "hours.hpp"
#include "intervals.hpp"

class Person {
public:
    explicit Person(std::string name) : name(std::move(name)) {}

    std::string name;
    Hours hours;

    // Replaces the working hours, for every day.
    void setHours(const std::string& start, const std::string& end) {
        hours = Hours(start, end);
    }

    // Marks [start, end) busy. A busy time that ends at or before it starts is ignored.
    void addBusy(int start, int end) {
        if (start >= end) return;
        // The first busy time that ends at or after this one starts, and one past the last that starts at or before this one ends.
        auto i = std::lower_bound(ends_.begin(), ends_.end(), start) - ends_.begin();
        auto j = std::upper_bound(starts_.begin(), starts_.end(), end) - starts_.begin();
        if (i < j) {
            start = std::min(start, starts_[i]);
            end = std::max(end, ends_[j - 1]);
        }
        starts_.erase(starts_.begin() + i, starts_.begin() + std::max(i, j));
        ends_.erase(ends_.begin() + i, ends_.begin() + std::max(i, j));
        starts_.insert(starts_.begin() + i, start);
        ends_.insert(ends_.begin() + i, end);
    }

    // The busy times that overlap [lo, hi), in time order.
    IntervalList busyBetween(int lo, int hi) const {
        IntervalList out;
        std::ptrdiff_t from = std::upper_bound(ends_.begin(), ends_.end(), lo) - ends_.begin();
        std::ptrdiff_t to = std::lower_bound(starts_.begin(), starts_.end(), hi) - starts_.begin();
        for (std::ptrdiff_t k = from; k < to; k++) out.emplace_back(starts_[k], ends_[k]);
        return out;
    }

    // The times in [lo, hi) when this person is working and not busy, in time order.
    IntervalList free(int lo, int hi) const {
        return intervals::subtract(hours.windows(lo, hi), busyBetween(lo, hi));
    }

    // The first minute at or after t when this person is working and not busy.
    int nextFree(int t) const {
        for (;;) {
            t = std::max(t, hours.windowAt(t).first);
            std::ptrdiff_t k = std::upper_bound(starts_.begin(), starts_.end(), t) - starts_.begin() - 1;
            if (k >= 0 && ends_[k] > t) {
                t = ends_[k];
            } else {
                return t;
            }
        }
    }

    // For a minute t when this person is free: the first minute after it when they aren't.
    int freeUntil(int t) const {
        int end = hours.windowAt(t).second;
        auto k = static_cast<std::size_t>(std::upper_bound(starts_.begin(), starts_.end(), t) - starts_.begin());
        return k < starts_.size() ? std::min(end, starts_[k]) : end;
    }

private:
    // The busy times, merged and in time order: the k-th runs from starts_[k] up to ends_[k]. Merged, so both
    // vectors are sorted and a binary search finds the busy times near any minute.
    std::vector<int> starts_;
    std::vector<int> ends_;
};
