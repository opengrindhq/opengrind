// Cost of goods: what left the shelves and what came back, day by day.
#pragma once

#include <algorithm>
#include <string>
#include <vector>

// One item's shipments and returns in day order, each with its cost in cents: plus for goods out, minus for goods back.
class CostHistory {
public:
    void record(const std::string& day, long long amount) {
        days_.push_back(day);
        amounts_.push_back(amount);
    }

    // The cost of goods from day start to day end.
    long long between(const std::string& start, const std::string& end) const {
        if (start > end) return 0;
        auto first = std::lower_bound(days_.begin(), days_.end(), start) - days_.begin();
        auto last = std::lower_bound(days_.begin(), days_.end(), end) - days_.begin();
        long long total = 0;
        for (auto i = first; i < last; i++) total += amounts_[static_cast<std::size_t>(i)];
        return total;
    }

private:
    std::vector<std::string> days_;
    std::vector<long long> amounts_;
};
