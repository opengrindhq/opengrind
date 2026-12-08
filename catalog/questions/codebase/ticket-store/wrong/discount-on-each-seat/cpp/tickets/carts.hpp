// Each buyer's cart: the seats they mean to buy, until they check out.
#pragma once

#include <algorithm>
#include <string>
#include <vector>

#include "events.hpp"
#include "pricing.hpp"

// One seat in a cart.
struct Line {
    Event* event;
    int seat;
};

class Cart {
public:
    static constexpr std::size_t MOST_SEATS = 10;  // in one cart, across every event

    std::string buyer;
    std::vector<Line> lines;  // in the order they were added

    explicit Cart(std::string who) : buyer(std::move(who)) {}

    bool has(const Event* event, int seat) const { return find(event, seat) != lines.end(); }
    bool isFull() const { return lines.size() >= MOST_SEATS; }
    bool isEmpty() const { return lines.empty(); }
    void add(Event* event, int seat) { lines.push_back({event, seat}); }
    void clear() { lines.clear(); }

    // Takes a seat out of the cart. False if it wasn't in it.
    bool remove(const Event* event, int seat) {
        auto it = find(event, seat);
        if (it == lines.end()) return false;
        lines.erase(it);
        return true;
    }

    // What the cart page shows the buyer: the seats' prices added up, after the code.
    int total(const DiscountCodes& codes, const std::string& code) const {
        int total = 0;
        for (const Line& line : lines) total += codes.apply(code, line.event->price);
        return total;
    }

private:
    std::vector<Line>::const_iterator find(const Event* event, int seat) const {
        return std::find_if(lines.begin(), lines.end(),
                            [&](const Line& line) { return line.event == event && line.seat == seat; });
    }
    std::vector<Line>::iterator find(const Event* event, int seat) {
        return std::find_if(lines.begin(), lines.end(),
                            [&](const Line& line) { return line.event == event && line.seat == seat; });
    }
};
