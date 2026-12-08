// The shop's backend: the calls its pages make.
#pragma once

#include <memory>
#include <string>
#include <unordered_map>
#include <unordered_set>
#include <vector>

#include "carts.hpp"
#include "dates.hpp"
#include "events.hpp"
#include "holds.hpp"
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

    // Puts one seat in the buyer's cart. False if there is no such seat, it is sold or held by someone else, it is in
    // the cart already, or the cart is full.
    bool addToCart(const std::string& buyer, const std::string& event, int seat) {
        Event* found = events_.get(event);
        if (found == nullptr || !found->hasSeat(seat) || !found->isFree(seat)) return false;
        if (heldByAnother(buyer, *found, seat)) return false;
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
        bool blocked = false;
        for (const Line& line : cart.lines) blocked = heldByAnother(buyer, *line.event, line.seat) || blocked;
        Order* order = blocked ? nullptr : orders_.place(cart, code);
        cart.clear();
        if (order == nullptr) return -1;
        for (const Line& line : order->seats) holds_.release(line.event->id, line.seat);
        return order->paid;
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
        if (found == nullptr) return 0;
        int left = 0;
        for (const auto& item : found->seats) {
            if (item.second.isFree() && holds_.holder(found->id, item.first) == nullptr) left++;
        }
        return left;
    }

    // Holds every one of the seats for the buyer for ten minutes, or none of them.
    bool hold(const std::string& buyer, const std::string& event, const std::vector<int>& seats) {
        Event* found = events_.get(event);
        if (found == nullptr || seats.empty()) return false;
        if (std::unordered_set<int>(seats.begin(), seats.end()).size() != seats.size()) return false;
        if (holds_.heldBy(buyer, found->id) + static_cast<long long>(seats.size()) > Holds::MOST_SEATS_HELD) return false;
        for (int seat : seats) {
            if (!found->hasSeat(seat) || !found->isFree(seat) || holds_.holder(found->id, seat) != nullptr) return false;
        }
        holds_.hold(buyer, found->id, seats);
        return true;
    }

    // Moves the shop's clock on by some seconds.
    void advance(int seconds) {
        if (seconds > 0) holds_.advance(seconds);
    }

private:
    bool heldByAnother(const std::string& buyer, const Event& event, int seat) const {
        const std::string* holder = holds_.holder(event.id, seat);
        return holder != nullptr && *holder != buyer;
    }

    Cart& cartOf(const std::string& buyer) {
        auto it = carts_.find(buyer);
        if (it == carts_.end()) it = carts_.emplace(buyer, Cart(buyer)).first;
        return it->second;
    }

    EventCatalog events_;
    DiscountCodes codes_;
    Orders orders_;
    std::unordered_map<std::string, Cart> carts_;
    Holds holds_;
};
