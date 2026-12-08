// The board in order, kept sorted as scores arrive.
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
        insert(entry.get());
    }

    std::shared_ptr<Entry> remove(const std::string& name) {
        std::shared_ptr<Entry> entry = entries_.at(name);
        entries_.erase(name);
        order_.erase(std::find(order_.begin(), order_.end(), entry.get()));
        return entry;
    }

    void raiseScore(Entry* entry, int score, long long reached) {
        order_.erase(std::find(order_.begin(), order_.end(), entry));
        entry->score = score;
        entry->reached = reached;
        insert(entry);
    }

    Order ordered() const { return Order(order_); }

    // Looks for the player from the top of the order.
    int indexOf(const std::string& name) const {
        const Entry* entry = get(name);
        if (entry == nullptr) return -1;
        return static_cast<int>(std::find(order_.begin(), order_.end(), entry) - order_.begin());
    }

private:
    void insert(const Entry* entry) {
        order_.insert(std::lower_bound(order_.begin(), order_.end(), entry, before), entry);
    }

    std::unordered_map<std::string, std::shared_ptr<Entry>> entries_;  // player id -> Entry
    std::vector<const Entry*> order_;                                  // every entry, best first
};
