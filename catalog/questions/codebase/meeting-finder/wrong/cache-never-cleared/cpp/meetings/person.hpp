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
        if (start < end) busy_.emplace_back(start, end);
    }

    // The busy times that overlap [lo, hi), in time order.
    IntervalList busyBetween(int lo, int hi) const {
        IntervalList out;
        merge();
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
        merge();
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
        merge();
        int end = hours.windowAt(t).second;
        auto k = static_cast<std::size_t>(std::upper_bound(starts_.begin(), starts_.end(), t) - starts_.begin());
        return k < starts_.size() ? std::min(end, starts_[k]) : end;
    }

private:
    // Merged on first use: starts and ends of the busy times, in time order.
    void merge() const {
        if (merged_) return;
        IntervalList list = intervals::merge(busy_);
        for (const Interval& interval : list) {
            starts_.push_back(interval.first);
            ends_.push_back(interval.second);
        }
        merged_ = true;
    }

    IntervalList busy_;  // (start, end) pairs, in the order they were added
    mutable bool merged_ = false;
    mutable std::vector<int> starts_;
    mutable std::vector<int> ends_;
};
