// Events, their seats, and the catalogue the search pages read.
#pragma once

#include <algorithm>
#include <memory>
#include <string>
#include <unordered_map>
#include <vector>

#include "dates.hpp"

struct Seat {
    int number;
    int order = 0;  // the order that bought it, or 0 while it is for sale

    explicit Seat(int n) : number(n) {}
    bool isFree() const { return order == 0; }
};

class Event {
public:
    std::string id;
    std::string when;     // for the pages
    long long starts;     // in minutes, see dates.hpp
    int capacity;
    int price;            // in cents, for each seat
    std::unordered_map<int, Seat> seats;

    Event(std::string id, std::string when, long long starts, int capacity, int price)
        : id(std::move(id)), when(std::move(when)), starts(starts), capacity(capacity), price(price) {
        seats.reserve(static_cast<std::size_t>(capacity));
        for (int number = 1; number <= capacity; number++) seats.emplace(number, Seat(number));
    }

    bool hasSeat(int number) const { return seats.count(number) > 0; }
    bool isFree(int number) const { return seats.at(number).isFree(); }

    void sell(int number, int orderNumber) {
        seats.at(number).order = orderNumber;
    }

    void release(int number) {
        seats.at(number).order = 0;
    }

    int seatsLeft() const {
        int left = 0;
        for (const auto& item : seats) {
            if (item.second.isFree()) left++;
        }
        return left;
    }
};

// Every event, and the search the shop's pages make.
class EventCatalog {
public:
    // Adds an event. An id already in the catalogue is left as it was.
    bool add(std::unique_ptr<Event> event) {
        if (byId_.count(event->id) > 0) return false;
        byId_[event->id] = event.get();
        events_.push_back(std::move(event));
        return true;
    }

    Event* get(const std::string& id) const {
        auto it = byId_.find(id);
        return it == byId_.end() ? nullptr : it->second;
    }

    // The events from firstDay to lastDay, both days included, earliest first.
    std::vector<Event*> between(const std::string& firstDay, const std::string& lastDay) const {
        long long start = dates::parseDay(firstDay);
        long long end = dates::parseDay(lastDay);
        std::vector<Event*> found;
        for (const auto& event : events_) {
            if (start <= event->starts && event->starts <= end) found.push_back(event.get());
        }
        return earliestFirst(std::move(found));
    }

    // Events in the order they happen. Events at the same time keep the order they came in.
    static std::vector<Event*> earliestFirst(std::vector<Event*> found) {
        std::stable_sort(found.begin(), found.end(),
                         [](const Event* a, const Event* b) { return a->when < b->when; });
        return found;
    }

private:
    std::vector<std::unique_ptr<Event>> events_;  // in the order they were added
    std::unordered_map<std::string, Event*> byId_;
};
