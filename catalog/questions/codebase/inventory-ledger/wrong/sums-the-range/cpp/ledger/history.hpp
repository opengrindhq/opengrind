// Cost of goods: what left the shelves and what came back, day by day.
#pragma once

#include <algorithm>
#include <string>
#include <vector>

// One item's shipments and returns in day order, each with its cost in cents: plus for goods out, minus for goods
// back. totals_[i] is the sum of the first i + 1 amounts, so any run of days costs two lookups.
class CostHistory {
public:
    void record(const std::string& day, long long amount) {
        days_.push_back(day);
        totals_.push_back(amount);
    }

    // Forgets the latest amount, when the move that recorded it is undone.
    void dropLast() {
        days_.pop_back();
        totals_.pop_back();
    }

    // The cost of goods from day start to day end, both days included.
    long long between(const std::string& start, const std::string& end) const {
        if (start > end) return 0;
        auto first = std::lower_bound(days_.begin(), days_.end(), start);
        auto last = std::upper_bound(days_.begin(), days_.end(), end);
        long long total = 0;
        for (auto i = first - days_.begin(); i < last - days_.begin(); i++) total += totals_[static_cast<std::size_t>(i)];
        return total;
    }

private:
    long long before(std::ptrdiff_t i) const { return i == 0 ? 0 : totals_[static_cast<std::size_t>(i - 1)]; }

    std::vector<std::string> days_;
    std::vector<long long> totals_;
};
