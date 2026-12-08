// The board in order: who is first, who is second, and so on.
//
// Sorting the whole board is the expensive part, so it is done only when a query needs the order and
// something has changed since the last sort.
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

class Standings {
public:
    std::size_t size() const { return entries_.size(); }

    bool contains(const std::string& name) const { return entries_.count(name) > 0; }

    Entry* get(const std::string& name) const {
        auto it = entries_.find(name);
        return it == entries_.end() ? nullptr : it->second.get();
    }

    // Puts a new player on the board.
    void add(Entry entry) {
        std::string name = entry.name;
        entries_[name] = std::make_shared<Entry>(std::move(entry));
        changed();
    }

    // Marks the order out of date, so the next query sorts again.
    void changed() { sorted_ = false; }

    // Every entry, best first.
    Order ordered() {
        if (!sorted_) {
            order_.clear();
            for (const auto& item : entries_) order_.push_back(item.second.get());
            std::sort(order_.begin(), order_.end(), [](const Entry* a, const Entry* b) {
                if (a->score != b->score) return a->score > b->score;
                return a->reached > b->reached;
            });
            place_.clear();
            for (std::size_t i = 0; i < order_.size(); i++) place_[order_[i]->name] = static_cast<int>(i);
            sorted_ = true;
        }
        return Order(order_);
    }

    // Where the player is in ordered(), counting from 0, or -1 when they aren't on the board.
    int indexOf(const std::string& name) {
        ordered();
        auto it = place_.find(name);
        return it == place_.end() ? -1 : it->second;
    }

private:
    std::unordered_map<std::string, std::shared_ptr<Entry>> entries_;  // player id -> Entry
    std::vector<const Entry*> order_;                                  // every entry, best first, as of the last sort
    std::unordered_map<std::string, int> place_;                       // player id -> index in order_
    bool sorted_ = true;
};
