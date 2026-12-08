// The stretches of the board the game shows: the top, and the players around one player.
#pragma once

#include <algorithm>
#include <string>
#include <vector>

#include "entry.hpp"
#include "standings.hpp"

namespace window {

inline std::vector<std::string> shown(const Order& order, std::size_t start, std::size_t stop) {
    std::vector<std::string> out;
    for (const Entry* entry : order.slice(start, stop)) out.push_back(entry->show());
    return out;
}

// The first k entries of order as text, or all of them when there are fewer.
inline std::vector<std::string> first(const Order& order, int k) {
    if (k <= 0) return {};
    return shown(order, 0, static_cast<std::size_t>(k));
}

// The entries from `distance` places above index to `distance` places below it, cut at the ends.
inline std::vector<std::string> around(const Order& order, int index, int distance) {
    if (distance < 0) return {};
    long long start = std::max(0LL, static_cast<long long>(index) - distance);
    return shown(order, static_cast<std::size_t>(start), static_cast<std::size_t>(static_cast<long long>(index) + distance + 1));
}

// Page `number` of the board, counting from 1, `size` entries to a page; empty past the end.
inline std::vector<std::string> page(const Order& order, int number, int size) {
    if (number < 1 || size < 1) return {};
    long long start = static_cast<long long>(number - 1) * size;
    if (start >= static_cast<long long>(order.size())) return {};
    return shown(order, static_cast<std::size_t>(start), static_cast<std::size_t>(start + size));
}

}  // namespace window
