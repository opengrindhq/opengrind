// The latest searches, for the support console. Suggestions never read it.
//
// Support opens it when someone asks why a word is, or isn't, suggested.
#pragma once

#include <algorithm>
#include <deque>
#include <string>
#include <unordered_map>
#include <utility>
#include <vector>

#include "ranking.hpp"

class SearchLog {
public:
    explicit SearchLog(std::size_t keep = 200) : keep_(keep) {}

    void record(const std::string& word, int count) {
        if (latest_.size() == keep_) latest_.pop_front();
        latest_.push_back({word, count});
        searches_ += count;
    }

    // Counts a search the service turned away: a word or count it doesn't take.
    void ignored() { ignored_++; }

    // The latest n searches, newest first.
    std::vector<Match> latest(std::size_t n = 20) const {
        std::vector<Match> found;
        for (auto it = latest_.rbegin(); it != latest_.rend() && found.size() < n; ++it) found.push_back(*it);
        return found;
    }

    // The words searched most among the latest searches, with their searches, most first.
    std::vector<Match> busiest(std::size_t n = 10) const {
        std::unordered_map<std::string, int> tally;
        for (const Match& search : latest_) tally[search.word] += search.count;
        std::vector<Match> order;
        for (const auto& entry : tally) order.push_back({entry.first, entry.second});
        std::sort(order.begin(), order.end(), ranking::before);
        if (order.size() > n) order.resize(n);
        return order;
    }

    std::vector<std::pair<std::string, long long>> totals() const { return {{"searches", searches_}, {"ignored", ignored_}}; }

private:
    std::size_t keep_;
    std::deque<Match> latest_;  // oldest first
    long long searches_ = 0;
    long long ignored_ = 0;
};
