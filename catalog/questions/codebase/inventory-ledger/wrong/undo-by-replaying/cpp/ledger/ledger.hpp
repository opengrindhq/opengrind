// The warehouse's stock ledger: the calls the warehouse screens make.
#pragma once

#include <functional>
#include <map>
#include <memory>
#include <string>
#include <vector>

#include "days.hpp"
#include "history.hpp"
#include "lots.hpp"
#include "money.hpp"
#include "shipments.hpp"

class InventoryLedger {
public:
    // Records a receipt of quantity units of item at unitCost dollars each. False if nothing was recorded.
    bool receive(const std::string& day, const std::string& item, int quantity, const std::string& unitCost) {
        if (quantity < 1 || !inOrder(day)) return false;
        long long mills;
        try {
            mills = money::parseCost(unitCost);
        } catch (const money::CostError&) {
            return false;
        }
        Stock& shelf = stockOf(item);
        Move move("receipt", day, item);
        move.receiptMills = shelf.receiptMills;
        moves_.push_back(std::move(move));
        shelf.receive(day, quantity, mills);
        moves_.back().call = [this, day, item, quantity, unitCost] { receive(day, item, quantity, unitCost); };
        return true;
    }

    // Ships quantities[i] units of items[i], oldest stock first, all or nothing. Returns the shipment's cost in
    // cents, or -1 if nothing was shipped.
    int ship(const std::string& day, const std::vector<std::string>& items, const std::vector<int>& quantities) {
        if (items.empty() || items.size() != quantities.size() || !inOrder(day)) return -1;
        std::map<std::string, long long> wanted;
        for (std::size_t i = 0; i < items.size(); i++) {
            if (quantities[i] < 1) return -1;
            wanted[items[i]] += quantities[i];
        }
        for (const auto& line : wanted) {
            if (onHand(line.first) < line.second) return -1;
        }
        auto shipment = std::make_shared<Shipment>(static_cast<int>(shipments_.size()) + 1, day);
        for (std::size_t i = 0; i < items.size(); i++) {
            Stock& shelf = stockOf(items[i]);
            std::size_t firstBefore = shelf.first;
            std::vector<Piece> pieces = shelf.take(quantities[i]);
            shipment->add(items[i], pieces, firstBefore);
            long long cost = 0;
            for (const Piece& piece : pieces) cost += piece.cost();
            historyOf(items[i]).record(day, cost);
        }
        shipments_.push_back(shipment);
        moves_.push_back(Move("shipment", day, ""));
        moves_.back().call = [this, day, items, quantities] { ship(day, items, quantities); };
        return static_cast<int>(shipment->cost());
    }

    // A customer sends back quantity units of item from a shipment, by its number. Returns what the units cost,
    // in cents, or -1 if the return was refused.
    int returnUnits(const std::string& day, int shipment, const std::string& item, int quantity) {
        if (shipment < 1 || shipment > static_cast<int>(shipments_.size()) || !inOrder(day)) return -1;
        std::shared_ptr<Shipment> found = shipments_[static_cast<std::size_t>(shipment) - 1];
        if (!found->canReturn(item, quantity)) return -1;
        Stock& shelf = stockOf(item);
        long long cost = 0;
        std::vector<Piece> back = found->comingBack(item, quantity);
        for (const Piece& piece : back) {
            shelf.add(std::make_shared<Lot>(day, piece.units, piece.lot->unitMills, "return"));
            cost += piece.cost();
        }
        found->returned[item] += quantity;
        historyOf(item).record(day, -cost);
        Move move("return", day, item);
        move.shipment = found;
        move.quantity = quantity;
        move.lotsAdded = static_cast<int>(back.size());
        moves_.push_back(std::move(move));
        moves_.back().call = [this, day, shipment, item, quantity] { returnUnits(day, shipment, item, quantity); };
        return static_cast<int>(cost);
    }

    // A stock count found `counted` units of item on the shelf; the ledger is corrected to match. Missing units
    // are written off, oldest first; extra units join the shelf at the latest receipt's cost. False if nothing
    // was recorded.
    bool count(const std::string& day, const std::string& item, int counted) {
        if (counted < 0 || !inOrder(day)) return false;
        Stock& shelf = stockOf(item);
        Move move("count", day, item);
        if (counted < shelf.onHand) {
            move.firstBefore = shelf.first;
            move.writtenOff = shelf.take(shelf.onHand - counted);
            move.wroteOff = true;
        } else if (counted > shelf.onHand) {
            shelf.add(std::make_shared<Lot>(day, counted - shelf.onHand, shelf.receiptMills, "count"));
            move.added = true;
        }
        moves_.push_back(std::move(move));
        moves_.back().call = [this, day, item, counted] { count(day, item, counted); };
        return true;
    }

    // Takes back the latest move still standing and returns its kind, or "" when there is none.
    std::string undo() {
        if (moves_.empty()) return "";
        std::vector<std::function<void()>> log;
        for (std::size_t i = 0; i + 1 < moves_.size(); i++) log.push_back(moves_[i].call);
        std::string kind = moves_.back().kind;
        stock_.clear();
        history_.clear();
        shipments_.clear();
        moves_.clear();
        for (const auto& call : log) call();
        return kind;
    }

    std::string undoOne() {
        if (moves_.empty()) return "";
        Move move = std::move(moves_.back());
        moves_.pop_back();
        if (move.kind == "receipt") {
            Stock& shelf = stock_.at(move.item);
            shelf.dropLast();
            shelf.receiptMills = move.receiptMills;
        } else if (move.kind == "shipment") {
            std::shared_ptr<Shipment> shipment = shipments_.back();
            shipments_.pop_back();
            for (auto it = shipment->lines.rbegin(); it != shipment->lines.rend(); ++it) {
                stock_.at(it->item).putBack(it->pieces, it->firstBefore);
                history_.at(it->item).dropLast();
            }
        } else if (move.kind == "return") {
            Stock& shelf = stock_.at(move.item);
            for (int i = 0; i < move.lotsAdded; i++) shelf.dropLast();
            move.shipment->returned[move.item] -= move.quantity;
            history_.at(move.item).dropLast();
        } else if (move.wroteOff) {
            stock_.at(move.item).putBack(move.writtenOff, move.firstBefore);
        } else if (move.added) {
            stock_.at(move.item).dropLast();
        }
        return move.kind;
    }

    int onHand(const std::string& item) const {
        auto found = stock_.find(item);
        return found == stock_.end() ? 0 : found->second.onHand;
    }

    // What the item's units on the shelf are worth, in cents.
    int value(const std::string& item) const {
        auto found = stock_.find(item);
        return found == stock_.end() ? 0 : static_cast<int>(found->second.value());
    }

    // The cost of the item's units shipped from day start to day end, less the cost of its units returned then.
    int costOfGoods(const std::string& item, const std::string& start, const std::string& end) const {
        auto found = history_.find(item);
        if (found == history_.end() || !days::isDay(start) || !days::isDay(end)) return 0;
        return static_cast<int>(found->second.between(start, end));
    }

private:
    // One recorded move, with what undoing it needs.
    struct Move {
        std::string kind;  // "receipt", "shipment", "return" or "count"
        std::string day;
        std::string item;
        long long receiptMills = 0;           // receipt: the latest receipt's cost before it
        std::shared_ptr<Shipment> shipment;   // return: the shipment it came back from
        int quantity = 0;                     // return: units back
        int lotsAdded = 0;                    // return: lots it added
        std::vector<Piece> writtenOff;        // count that found fewer: what it took
        std::size_t firstBefore = 0;
        bool wroteOff = false;
        bool added = false;                   // count that found more
        std::function<void()> call;

        Move(std::string kind, std::string day, std::string item)
            : kind(std::move(kind)), day(std::move(day)), item(std::move(item)) {}
    };

    // A move can be recorded if the day is real and no earlier than the latest move still standing.
    bool inOrder(const std::string& day) const {
        return days::isDay(day) && (moves_.empty() || day >= moves_.back().day);
    }

    Stock& stockOf(const std::string& item) {
        return stock_.try_emplace(item, item).first->second;
    }

    CostHistory& historyOf(const std::string& item) { return history_[item]; }

    std::map<std::string, Stock> stock_;
    std::map<std::string, CostHistory> history_;
    std::vector<std::shared_ptr<Shipment>> shipments_;  // shipment number n is shipments_[n - 1]
    std::vector<Move> moves_;                           // moves still standing, oldest first
};
