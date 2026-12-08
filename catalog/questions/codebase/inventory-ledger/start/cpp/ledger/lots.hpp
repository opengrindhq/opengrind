// The stock of one item: its lots in the order they joined the shelf, and taking from the oldest.
#pragma once

#include <algorithm>
#include <memory>
#include <string>
#include <utility>
#include <vector>

#include "money.hpp"

// Units that joined the shelf together at one unit cost: a receipt, a return, or extra units a count found.
struct Lot {
    std::string day;
    int quantity;
    int left;
    long long unitMills;
    std::string source;  // "receipt", "return" or "count"

    Lot(std::string day, int quantity, long long unitMills, std::string source)
        : day(std::move(day)), quantity(quantity), left(quantity), unitMills(unitMills), source(std::move(source)) {}
};

// Units that one line of a move took from one lot.
struct Piece {
    std::shared_ptr<Lot> lot;
    int units;

    Piece(std::shared_ptr<Lot> lot, int units) : lot(std::move(lot)), units(units) {}

    long long cost() const { return money::pieceCost(units, lot->unitMills); }
};

class Stock {
public:
    std::string item;
    std::vector<std::shared_ptr<Lot>> lots;  // oldest first; used-up lots stay, so the stock report can show where units went
    int onHand = 0;
    long long receiptMills = 0;              // unit cost of the latest receipt, for counts that find extra units

    explicit Stock(std::string item) : item(std::move(item)) {}

    void receive(const std::string& day, int quantity, long long unitMills) {
        add(std::make_shared<Lot>(day, quantity, unitMills, "receipt"));
        receiptMills = unitMills;
    }

    void add(std::shared_ptr<Lot> lot) {
        onHand += lot->left;
        lots.push_back(std::move(lot));
    }

    // Takes from the oldest lots first and returns the pieces. The caller has checked there are enough units.
    std::vector<Piece> take(int quantity) {
        std::vector<Piece> pieces;
        int wanted = quantity;
        for (const std::shared_ptr<Lot>& lot : lots) {
            if (wanted == 0) break;
            if (lot->left == 0) continue;
            int units = std::min(wanted, lot->left);
            lot->left -= units;
            wanted -= units;
            pieces.emplace_back(lot, units);
        }
        onHand -= quantity;
        return pieces;
    }

    // What the shelf is worth, in cents.
    long long value() const {
        long long total = 0;
        for (const auto& lot : lots) total += lot->left * money::cents(lot->unitMills);
        return total;
    }
};
