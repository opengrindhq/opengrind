// The warehouse's stock ledger: the calls the warehouse screens make.
#pragma once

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
        stockOf(item).receive(day, quantity, mills);
        lastDay_ = day;
        return true;
    }

    // Ships quantities[i] units of items[i], oldest stock first, all or nothing. Returns the shipment's cost in
    // cents, or -1 if nothing was shipped.
    int ship(const std::string& day, const std::vector<std::string>& items, const std::vector<int>& quantities) {
        if (items.empty() || items.size() != quantities.size() || !inOrder(day)) return -1;
        for (std::size_t i = 0; i < items.size(); i++) {
            if (quantities[i] < 1 || onHand(items[i]) < quantities[i]) return -1;
        }
        auto shipment = std::make_shared<Shipment>(static_cast<int>(shipments_.size()) + 1, day);
        for (std::size_t i = 0; i < items.size(); i++) {
            std::vector<Piece> pieces = stockOf(items[i]).take(quantities[i]);
            shipment->add(items[i], pieces);
            long long cost = 0;
            for (const Piece& piece : pieces) cost += piece.cost();
            historyOf(items[i]).record(day, cost);
        }
        shipments_.push_back(shipment);
        lastDay_ = day;
        return static_cast<int>(shipment->cost());
    }

    // A customer sends back quantity units of item from a shipment, by its number. Returns what the units cost,
    // in cents, or -1 if the return was refused.
    int returnUnits(const std::string& day, int shipment, const std::string& item, int quantity) {
        if (shipment < 1 || shipment > static_cast<int>(shipments_.size()) || !inOrder(day)) return -1;
        std::shared_ptr<Shipment> found = shipments_[static_cast<std::size_t>(shipment) - 1];
        if (!found->canReturn(item, quantity)) return -1;
        Stock& shelf = stockOf(item);
        auto lot = std::make_shared<Lot>(day, quantity, shelf.receiptMills, "return");
        shelf.add(lot);
        found->returned[item] += quantity;
        long long cost = money::pieceCost(quantity, lot->unitMills);
        historyOf(item).record(day, -cost);
        lastDay_ = day;
        return static_cast<int>(cost);
    }

    // A stock count found `counted` units of item on the shelf; the ledger is corrected to match. Missing units
    // are written off, oldest first; extra units join the shelf at the latest receipt's cost. False if nothing
    // was recorded.
    bool count(const std::string& day, const std::string& item, int counted) {
        if (counted < 0 || !inOrder(day)) return false;
        Stock& shelf = stockOf(item);
        if (counted < shelf.onHand) {
            shelf.take(shelf.onHand - counted);
        } else if (counted > shelf.onHand) {
            shelf.add(std::make_shared<Lot>(day, counted - shelf.onHand, shelf.receiptMills, "count"));
        }
        lastDay_ = day;
        return true;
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
    // A move can be recorded if the day is real and no earlier than the latest move.
    bool inOrder(const std::string& day) const { return days::isDay(day) && day >= lastDay_; }

    Stock& stockOf(const std::string& item) { return stock_.try_emplace(item, item).first->second; }

    CostHistory& historyOf(const std::string& item) { return history_[item]; }

    std::map<std::string, Stock> stock_;
    std::map<std::string, CostHistory> history_;
    std::vector<std::shared_ptr<Shipment>> shipments_;  // shipment number n is shipments_[n - 1]
    std::string lastDay_;                               // day of the latest move; YYYY-MM-DD sorts as text
};
