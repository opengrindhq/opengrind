// Orders, and the zone each one was delivered from.
//
// An order belongs to the zone that covered its address when it was placed. Zones added later don't
// take orders from the past: the kitchen that cooked them has already been paid.
#pragma once

#include <algorithm>
#include <stdexcept>
#include <string>
#include <unordered_map>
#include <utility>
#include <vector>

class OrderBook {
public:
    void record(const std::string& order, const std::string& zoneId) {
        if (!zoneOf_.emplace(order, zoneId).second) {
            throw std::invalid_argument("order " + order + " was already placed");
        }
        if (!zoneId.empty()) {
            counts_[zoneId]++;
        } else {
            turnedAway_++;
        }
    }

    int count(const std::string& zoneId) const {
        auto it = counts_.find(zoneId);
        return it == counts_.end() ? 0 : it->second;
    }

    // The k zones with the most orders, most first, ties by id.
    std::vector<std::string> busiest(int k) const {
        std::vector<std::pair<std::string, int>> ranked(counts_.begin(), counts_.end());
        std::sort(ranked.begin(), ranked.end(), [](const auto& a, const auto& b) {
            return a.second != b.second ? a.second > b.second : a.first < b.first;
        });
        std::vector<std::string> out;
        for (std::size_t i = 0; i < ranked.size() && static_cast<int>(i) < k; i++) out.push_back(ranked[i].first);
        return out;
    }

    int turnedAway() const { return turnedAway_; }
    std::size_t size() const { return zoneOf_.size(); }

private:
    std::unordered_map<std::string, std::string> zoneOf_;  // order id -> zone id, "" when no zone covered it
    std::unordered_map<std::string, int> counts_;          // zone id -> orders so far
    int turnedAway_ = 0;
};
