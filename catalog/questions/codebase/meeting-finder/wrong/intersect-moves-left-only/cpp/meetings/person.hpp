// One person's calendar: their working hours and the times they're busy.
#pragma once

#include <string>
#include <utility>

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

    // The times in [lo, hi) when this person is working and not busy, in time order.
    IntervalList free(int lo, int hi) const {
        return intervals::subtract(hours.windows(lo, hi), intervals::merge(busy_));
    }

private:
    IntervalList busy_;  // (start, end) pairs, in the order they were added
};
