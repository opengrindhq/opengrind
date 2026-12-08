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
    std::size_t first = 0;                   // every lot before this is used up, every lot from it on has units left
    int onHand = 0;
    long long worth = 0;                     // what the shelf is worth in cents, kept up to date by every change
    long long receiptMills = 0;              // unit cost of the latest receipt, for counts that find extra units

    explicit Stock(std::string item) : item(std::move(item)) {}

    void receive(const std::string& day, int quantity, long long unitMills) {
        add(std::make_shared<Lot>(day, quantity, unitMills, "receipt"));
        receiptMills = unitMills;
    }

    void add(std::shared_ptr<Lot> lot) {
        onHand += lot->left;
        worth += money::pieceCost(lot->left, lot->unitMills);
        lots.push_back(std::move(lot));
    }

    // Removes the newest lot, when the move that added it is undone. Nothing has been taken from it.
    void dropLast() {
        const Lot& lot = *lots.back();
        onHand -= lot.left;
        worth -= money::pieceCost(lot.left, lot.unitMills);
        lots.pop_back();
    }

    // Takes from the oldest lots first and returns the pieces. The caller has checked there are enough units.
    std::vector<Piece> take(int quantity) {
        std::vector<Piece> pieces;
        while (quantity > 0) {
            const std::shared_ptr<Lot>& lot = lots[first];
            int units = std::min(quantity, lot->left);
            setLeft(*lot, lot->left - units);
            quantity -= units;
            pieces.emplace_back(lot, units);
            if (lot->left == 0) first++;
        }
        return pieces;
    }

    // Returns taken pieces to the lots they came from; firstBefore is where `first` stood before that take.
    void putBack(const std::vector<Piece>& pieces, std::size_t firstBefore) {
        for (auto it = pieces.rbegin(); it != pieces.rend(); ++it) setLeft(*it->lot, it->lot->left + it->units);
        first = firstBefore;
    }

    // What the shelf is worth, in cents.
    long long value() const {
        long long mills = 0;
        for (std::size_t i = first; i < lots.size(); i++) mills += lots[i]->left * lots[i]->unitMills;
        return money::cents(mills);
    }

private:
    void setLeft(Lot& lot, int left) {
        onHand += left - lot.left;
        worth += money::pieceCost(left, lot.unitMills) - money::pieceCost(lot.left, lot.unitMills);
        lot.left = left;
    }
};
