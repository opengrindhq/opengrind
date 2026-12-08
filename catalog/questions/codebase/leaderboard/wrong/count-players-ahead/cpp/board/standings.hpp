// The board: every player's entry, and the order worked out when it is asked for.
#pragma once

#include <algorithm>
#include <memory>
#include <string>
#include <unordered_map>
#include <vector>

#include "entry.hpp"

// The order as a read-only view: it can be measured and sliced, best first.
class Order {
public:
    explicit Order(const std::vector<const Entry*>& entries) : entries_(&entries) {}

    std::size_t size() const { return entries_->size(); }

    // The entries from start up to, not including, stop; cut at the end of the order.
    std::vector<const Entry*> slice(std::size_t start, std::size_t stop) const {
        stop = std::min(stop, size());
        if (start >= stop) return {};
        return std::vector<const Entry*>(entries_->begin() + start, entries_->begin() + stop);
    }

private:
    const std::vector<const Entry*>* entries_;
};

inline bool before(const Entry* a, const Entry* b) {
    if (a->score != b->score) return a->score > b->score;
    return a->reached < b->reached;
}

class Standings {
public:
    std::size_t size() const { return entries_.size(); }

    bool contains(const std::string& name) const { return entries_.count(name) > 0; }

    Entry* get(const std::string& name) const {
        auto it = entries_.find(name);
        return it == entries_.end() ? nullptr : it->second.get();
    }

    void add(std::shared_ptr<Entry> entry) { entries_[entry->name] = entry; }

    std::shared_ptr<Entry> remove(const std::string& name) {
        std::shared_ptr<Entry> entry = entries_.at(name);
        entries_.erase(name);
        return entry;
    }

    void raiseScore(Entry* entry, int score, long long reached) {
        entry->score = score;
        entry->reached = reached;
    }

    Order ordered() {
        order_.clear();
        for (const auto& item : entries_) order_.push_back(item.second.get());
        std::sort(order_.begin(), order_.end(), before);
        return Order(order_);
    }

    // The number of players ahead of this one, or -1 when they aren't on the board.
    int indexOf(const std::string& name) const {
        const Entry* entry = get(name);
        if (entry == nullptr) return -1;
        int ahead = 0;
        for (const auto& item : entries_) if (before(item.second.get(), entry)) ahead += 1;
        return ahead;
    }

private:
    std::unordered_map<std::string, std::shared_ptr<Entry>> entries_;  // player id -> Entry
    std::vector<const Entry*> order_;                                  // the last order worked out
};
