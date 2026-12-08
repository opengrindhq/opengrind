// Working hours: the same hours every day of the week, weekends included.
#pragma once

#include <algorithm>
#include <stdexcept>
#include <string>
#include <utility>

#include "clock.hpp"
#include "intervals.hpp"

// When someone works each day. If the end is earlier than the start, the hours run past midnight:
// 22:00 to 06:00 is a night shift that starts each evening and ends the next morning.
class Hours {
public:
    Hours() : Hours("09:00", "17:00") {}

    Hours(const std::string& startText, const std::string& endText) : start_(clk::parseHour(startText)), end_(clk::parseHour(endText)) {
        if (start_ == end_) throw std::invalid_argument("working hours must start and end at different times");
    }

    // How many minutes one day's hours last.
    int length() const {
        return clk::floorMod(end_ - start_, clk::kMinutesPerDay);
    }

    // The working windows that overlap [lo, hi), in time order, cut to fit inside it.
    IntervalList windows(int lo, int hi) const {
        IntervalList out;
        int firstDay = clk::floorDiv(lo, clk::kMinutesPerDay);
        int lastDay = clk::floorDiv(hi - 1, clk::kMinutesPerDay);
        for (int day = firstDay; day <= lastDay; day++) {
            int base = day * clk::kMinutesPerDay;
            // A night shift is cut at midnight into the morning end of it and the evening start of it.
            IntervalList parts;
            if (end_ < start_) {
                parts = {{base, base + end_}, {base + start_, base + clk::kMinutesPerDay}};
            } else {
                parts = {{base + start_, base + end_}};
            }
            for (const Interval& part : parts) {
                int start = std::max(part.first, lo), end = std::min(part.second, hi);
                if (start < end) out.emplace_back(start, end);
            }
        }
        return out;
    }

private:
    int start_;
    int end_;
};
