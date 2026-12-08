// Shipments: what each one took from the shelf, so that returns can be checked against it.
#pragma once

#include <algorithm>
#include <map>
#include <string>
#include <utility>
#include <vector>

#include "lots.hpp"

class Shipment {
public:
    // What one line took, and where the item's first open lot was before it, for undo.
    struct Line {
        std::string item;
        std::vector<Piece> pieces;
        std::size_t firstBefore;
    };

    int number;
    std::string day;
    std::map<std::string, std::vector<Piece>> pieces;  // item -> pieces its lines took, in the order taken
    std::map<std::string, int> returned;               // item -> units returned so far
    std::vector<Line> lines;

    Shipment(int number, std::string day) : number(number), day(std::move(day)) {}

    // Adds what one line took; firstBefore is the item's first open lot before the line.
    void add(const std::string& item, const std::vector<Piece>& taken, std::size_t firstBefore) {
        std::vector<Piece>& mine = pieces[item];
        mine.insert(mine.end(), taken.begin(), taken.end());
        returned.emplace(item, 0);
        lines.push_back(Line{item, taken, firstBefore});
    }

    int shipped(const std::string& item) const {
        auto found = pieces.find(item);
        int units = 0;
        if (found != pieces.end()) {
            for (const Piece& piece : found->second) units += piece.units;
        }
        return units;
    }

    // Whether quantity units of item can still come back from this shipment.
    bool canReturn(const std::string& item, int quantity) const {
        if (pieces.find(item) == pieces.end() || quantity < 1) return false;
        return quantity <= shipped(item) - returned.at(item);
    }

    // What a return of quantity units brings back, one piece per lot. Units taken last come back first.
    std::vector<Piece> comingBack(const std::string& item, int quantity) const {
        int skip = returned.at(item);
        const std::vector<Piece>& taken = pieces.at(item);
        std::vector<Piece> out;
        for (auto it = taken.rbegin(); it != taken.rend() && quantity > 0; ++it) {
            if (skip >= it->units) {
                skip -= it->units;
                continue;
            }
            int units = std::min(it->units - skip, quantity);
            skip = 0;
            if (!out.empty() && out.back().lot == it->lot) out.back().units += units;
            else out.emplace_back(it->lot, units);
            quantity -= units;
        }
        return out;
    }

    long long cost() const {
        long long total = 0;
        for (const auto& entry : pieces) {
            for (const Piece& piece : entry.second) total += piece.cost();
        }
        return total;
    }
};
