// The shop's backend: the calls its pages make.
#pragma once

#include <memory>
#include <string>
#include <unordered_map>
#include <vector>

#include "carts.hpp"
#include "dates.hpp"
#include "events.hpp"
#include "orders.hpp"
#include "paging.hpp"
#include "pricing.hpp"

class TicketStore {
public:
    TicketStore() : orders_(codes_) {}
    TicketStore(const TicketStore&) = delete;
    TicketStore& operator=(const TicketStore&) = delete;

    // Adds an event with seats numbered from 1, each at price cents. A time that can't be read adds nothing.
    void addEvent(const std::string& event, const std::string& when, int seats, int price) {
        long long starts;
        try {
            starts = dates::parseTime(when);
        } catch (const dates::DateError&) {
            return;
        }
        if (seats < 1 || price < 0) return;
        events_.add(std::make_unique<Event>(event, dates::strip(when), starts, seats, price));
    }

    // The ids of the events on one page of a search from day start to day end.
    std::vector<std::string> search(const std::string& start, const std::string& end, int page, int size) {
        std::vector<Event*> found;
        try {
            found = events_.between(start, end);
        } catch (const dates::DateError&) {
            return {};
        }
        std::vector<std::string> ids;
        for (Event* event : paging::pageOf(found, page, size)) ids.push_back(event->id);
        return ids;
    }

    void addCode(const std::string& code, int percent) { codes_.add(code, percent); }

    // Puts one seat in the buyer's cart. False if there is no such seat, it is sold, it is in the cart already, or
    // the cart is full.
    bool addToCart(const std::string& buyer, const std::string& event, int seat) {
        Event* found = events_.get(event);
        if (found == nullptr || !found->hasSeat(seat) || !found->isFree(seat)) return false;
        Cart& cart = cartOf(buyer);
        if (cart.has(found, seat) || cart.isFull()) return false;
        cart.add(found, seat);
        return true;
    }

    // Takes one seat out of the buyer's cart. False if it wasn't there.
    bool removeFromCart(const std::string& buyer, const std::string& event, int seat) {
        Event* found = events_.get(event);
        if (found == nullptr) return false;
        return cartOf(buyer).remove(found, seat);
    }

    // Buys the buyer's cart with a discount code, or "" for none. Returns the cents paid, or -1 if nothing was
    // bought. The cart is empty afterwards either way.
    int checkout(const std::string& buyer, const std::string& code) {
        Cart& cart = cartOf(buyer);
        Order* order = orders_.place(cart, code);
        cart.clear();
        return order == nullptr ? -1 : order->paid;
    }

    // Cancels an order by its number. Returns the cents paid back, or -1 for no such order or one already cancelled.
    int cancel(int order) {
        Order* cancelled = orders_.cancel(order);
        return cancelled == nullptr ? -1 : cancelled->paid;
    }

    // The numbers of the buyer's orders that haven't been cancelled, oldest first.
    std::vector<int> orders(const std::string& buyer) {
        std::vector<int> numbers;
        for (const Order* order : orders_.ofBuyer(buyer)) {
            if (!order->cancelled) numbers.push_back(order->number);
        }
        return numbers;
    }

    // How many of the event's seats are still for sale; 0 for an event we don't have.
    int seatsLeft(const std::string& event) {
        Event* found = events_.get(event);
        return found == nullptr ? 0 : found->seatsLeft();
    }

private:
    Cart& cartOf(const std::string& buyer) {
        auto it = carts_.find(buyer);
        if (it == carts_.end()) it = carts_.emplace(buyer, Cart(buyer)).first;
        return it->second;
    }

    EventCatalog events_;
    DiscountCodes codes_;
    Orders orders_;
    std::unordered_map<std::string, Cart> carts_;
};
