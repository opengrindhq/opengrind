// The board: every player's entry, and the order worked out again whenever something has changed.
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

    void add(std::shared_ptr<Entry> entry) {
        entries_[entry->name] = entry;
        changed();
    }

    std::shared_ptr<Entry> remove(const std::string& name) {
        std::shared_ptr<Entry> entry = entries_.at(name);
        entries_.erase(name);
        changed();
        return entry;
    }

    void raiseScore(Entry* entry, int score, long long reached) {
        entry->score = score;
        entry->reached = reached;
        changed();
    }

    void changed() { sorted_ = false; }

    Order ordered() {
        sort();
        return Order(order_);
    }

    int indexOf(const std::string& name) {
        sort();
        auto it = place_.find(name);
        return it == place_.end() ? -1 : it->second;
    }

private:
    void sort() {
        if (sorted_) return;
        order_.clear();
        for (const auto& item : entries_) order_.push_back(item.second.get());
        std::sort(order_.begin(), order_.end(), before);
        place_.clear();
        for (std::size_t i = 0; i < order_.size(); i++) place_[order_[i]->name] = static_cast<int>(i);
        sorted_ = true;
    }

    std::unordered_map<std::string, std::shared_ptr<Entry>> entries_;  // player id -> Entry
    std::vector<const Entry*> order_;                                  // every entry, best first, as of the last sort
    std::unordered_map<std::string, int> place_;                       // player id -> index in order_
    bool sorted_ = true;
};
