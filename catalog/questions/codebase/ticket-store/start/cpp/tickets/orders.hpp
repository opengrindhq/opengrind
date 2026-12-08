// Every order, and cancelling one.
#pragma once

#include <memory>
#include <string>
#include <unordered_map>
#include <vector>

#include "carts.hpp"
#include "pricing.hpp"

// What a checkout bought and what was paid for it.
struct Order {
    int number;
    std::string buyer;
    std::vector<Line> seats;  // as they were in the cart
    int paid;                 // in cents
    bool cancelled = false;
};

class Orders {
public:
    explicit Orders(const DiscountCodes& codes) : codes_(codes) {}

    // Buys every seat in the cart, or none of them. Returns the new order, or nullptr when the cart is empty or one
    // of its seats has been sold since it was added.
    Order* place(const Cart& cart, const std::string& code) {
        if (cart.isEmpty()) return nullptr;
        for (const Line& line : cart.lines) {
            if (!line.event->isFree(line.seat)) return nullptr;
        }
        int subtotal = cart.total(codes_, code);
        int paid = codes_.apply(code, subtotal);
        auto order = std::make_unique<Order>(
            Order{static_cast<int>(placed_.size()) + 1, cart.buyer, cart.lines, paid});
        for (const Line& line : order->seats) line.event->sell(line.seat, order->number);
        Order* made = order.get();
        placed_.push_back(std::move(order));
        byBuyer_[made->buyer].push_back(made);
        return made;
    }

    Order* get(int number) const {
        return number >= 1 && number <= static_cast<int>(placed_.size()) ? placed_[number - 1].get() : nullptr;
    }

    const std::vector<Order*>& ofBuyer(const std::string& buyer) const {
        static const std::vector<Order*> none;
        auto it = byBuyer_.find(buyer);
        return it == byBuyer_.end() ? none : it->second;
    }

    // Cancels an order and puts its seats back on sale. Returns the order, or nullptr if there is nothing to cancel.
    Order* cancel(int number) {
        Order* order = get(number);
        if (order == nullptr || order->cancelled) return nullptr;
        for (const Line& line : order->seats) line.event->release(line.seat);
        order->cancelled = true;
        return order;
    }

private:
    const DiscountCodes& codes_;
    std::vector<std::unique_ptr<Order>> placed_;                    // order n is placed_[n - 1]
    std::unordered_map<std::string, std::vector<Order*>> byBuyer_;  // oldest first
};
