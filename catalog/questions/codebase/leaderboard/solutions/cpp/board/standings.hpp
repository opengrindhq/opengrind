// The board in order: who is first, who is second, and so on.
//
// The order is kept as entries change, never sorted again. It lives in blocks: short sorted vectors,
// each wholly before the next. A change touches one block, and a place is the sizes of the blocks
// before it plus a binary search inside one. Nothing here costs more than the number of blocks.
#pragma once

#include <algorithm>
#include <memory>
#include <string>
#include <unordered_map>
#include <vector>

#include "entry.hpp"

// True when a is before b: best score first; on equal scores, the one that reached it first.
// reached is unique, so two entries never tie.
inline bool before(const Entry* a, const Entry* b) {
    if (a->score != b->score) return a->score > b->score;
    return a->reached < b->reached;
}

class Standings;

// The order as a read-only view: it can be measured and sliced, best first. Slicing reads only the blocks it covers.
class Order {
public:
    explicit Order(const Standings& standings) : standings_(&standings) {}

    std::size_t size() const;

    // The entries from start up to, not including, stop; cut at the end of the order.
    std::vector<const Entry*> slice(std::size_t start, std::size_t stop) const;

private:
    const Standings* standings_;
};

class Standings {
public:
    std::size_t size() const { return entries_.size(); }

    bool contains(const std::string& name) const { return entries_.count(name) > 0; }

    Entry* get(const std::string& name) const {
        auto it = entries_.find(name);
        return it == entries_.end() ? nullptr : it->second.get();
    }

    // Puts a player on the board.
    void add(std::shared_ptr<Entry> entry) {
        entries_[entry->name] = entry;
        insert(entry.get());
    }

    // Takes a player off the board and hands the entry back.
    std::shared_ptr<Entry> remove(const std::string& name) {
        std::shared_ptr<Entry> entry = entries_.at(name);
        entries_.erase(name);
        erase(entry.get());
        return entry;
    }

    // Moves a player to a better score: out of the old place, then into the new one.
    void raiseScore(Entry* entry, int score, long long reached) {
        erase(entry);
        entry->score = score;
        entry->reached = reached;
        insert(entry);
    }

    // Where the player is in the order, counting from 0, or -1 when they aren't on the board.
    int indexOf(const std::string& name) const {
        const Entry* entry = get(name);
        if (entry == nullptr) return -1;
        std::size_t j = blockFor(entry);
        std::size_t places = 0;
        for (std::size_t i = 0; i < j; i++) places += blocks_[i].size();
        return static_cast<int>(places + (lowerBound(blocks_[j], entry) - blocks_[j].begin()));
    }

    // The order as a read-only view.
    Order ordered() const { return Order(*this); }

    std::vector<const Entry*> slice(std::size_t start, std::size_t stop) const {
        std::vector<const Entry*> found;
        std::size_t skipped = 0;
        for (const auto& block : blocks_) {
            if (skipped + block.size() > start) {
                std::size_t from = start > skipped ? start - skipped : 0;
                for (std::size_t i = from; i < block.size() && skipped + i < stop; i++) found.push_back(block[i]);
            }
            skipped += block.size();
            if (skipped >= stop) break;
        }
        return found;
    }

private:
    static constexpr std::size_t LOAD = 300;  // a block splits in two when it passes twice this

    using Block = std::vector<Entry*>;

    static Block::const_iterator lowerBound(const Block& block, const Entry* entry) {
        return std::lower_bound(block.begin(), block.end(), entry, [](const Entry* a, const Entry* b) { return before(a, b); });
    }

    // The block that holds, or would hold, the entry: the first whose last entry is not before it.
    std::size_t blockFor(const Entry* entry) const {
        std::size_t lo = 0, hi = blocks_.size();
        while (lo < hi) {
            std::size_t mid = (lo + hi) / 2;
            if (before(blocks_[mid].back(), entry)) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }

    void insert(Entry* entry) {
        if (blocks_.empty()) {
            blocks_.push_back({entry});
            return;
        }
        std::size_t j = std::min(blockFor(entry), blocks_.size() - 1);
        Block& block = blocks_[j];
        block.insert(block.begin() + (lowerBound(block, entry) - block.begin()), entry);
        if (block.size() > 2 * LOAD) {
            Block tail(block.begin() + LOAD, block.end());
            block.resize(LOAD);
            blocks_.insert(blocks_.begin() + j + 1, std::move(tail));
        }
    }

    void erase(const Entry* entry) {
        std::size_t j = blockFor(entry);
        Block& block = blocks_[j];
        block.erase(block.begin() + (lowerBound(block, entry) - block.begin()));
        if (block.empty()) blocks_.erase(blocks_.begin() + j);
    }

    std::unordered_map<std::string, std::shared_ptr<Entry>> entries_;  // player id -> Entry
    std::vector<Block> blocks_;                                        // sorted runs of entries
};

inline std::size_t Order::size() const { return standings_->size(); }

inline std::vector<const Entry*> Order::slice(std::size_t start, std::size_t stop) const {
    return standings_->slice(start, stop);
}
