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
    int number;
    std::string day;
    std::map<std::string, std::vector<Piece>> pieces;  // item -> pieces its lines took, in the order taken
    std::map<std::string, int> returned;               // item -> units returned so far

    Shipment(int number, std::string day) : number(number), day(std::move(day)) {}

    // Adds what one line took.
    void add(const std::string& item, const std::vector<Piece>& taken) {
        std::vector<Piece>& mine = pieces[item];
        mine.insert(mine.end(), taken.begin(), taken.end());
        returned.emplace(item, 0);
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

    long long cost() const {
        long long total = 0;
        for (const auto& entry : pieces) {
            for (const Piece& piece : entry.second) total += piece.cost();
        }
        return total;
    }
};
