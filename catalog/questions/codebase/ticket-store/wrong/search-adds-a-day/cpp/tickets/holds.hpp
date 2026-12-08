// Seat holds: a buyer keeps seats for ten minutes while they decide, on the shop's own clock.
#pragma once

#include <queue>
#include <string>
#include <unordered_map>
#include <vector>

class Holds {
public:
    static constexpr int HOLD_SECONDS = 600;
    static constexpr int MOST_SEATS_HELD = 6;  // by one buyer, in one event

    // Who holds the seat now, or nullptr.
    const std::string* holder(const std::string& event, int seat) const {
        auto seats = holder_.find(event);
        if (seats == holder_.end()) return nullptr;
        auto held = seats->second.find(seat);
        return held == seats->second.end() ? nullptr : &held->second.buyer;
    }

    int heldIn(const std::string& event) const {
        auto it = inEvent_.find(event);
        return it == inEvent_.end() ? 0 : it->second;
    }

    int heldBy(const std::string& buyer, const std::string& event) const {
        auto it = byBuyer_.find(buyer + "\n" + event);
        return it == byBuyer_.end() ? 0 : it->second;
    }

    // Holds the seats for the buyer from now. The caller has checked that none is sold or held.
    void hold(const std::string& buyer, const std::string& event, const std::vector<int>& seats) {
        made_++;
        auto& held = holder_[event];
        for (int seat : seats) {
            held[seat] = Holder{buyer, made_};
            ending_.push(Ending{now_ + HOLD_SECONDS, made_, event, seat});
        }
        count(buyer, event, static_cast<int>(seats.size()));
    }

    // Ends the hold on one seat, if it has one: it was bought, or its time is up.
    void release(const std::string& event, int seat) {
        auto seats = holder_.find(event);
        if (seats == holder_.end()) return;
        auto held = seats->second.find(seat);
        if (held == seats->second.end()) return;
        std::string buyer = held->second.buyer;
        seats->second.erase(held);
        count(buyer, event, -1);
    }

    // Moves the clock on. A hold ends the moment its ten minutes are up.
    void advance(int seconds) {
        now_ += seconds;
        while (!ending_.empty() && ending_.top().ends <= now_) {
            Ending next = ending_.top();
            ending_.pop();
            auto seats = holder_.find(next.event);
            if (seats == holder_.end()) continue;
            auto held = seats->second.find(next.seat);
            if (held != seats->second.end() && held->second.hold == next.hold) release(next.event, next.seat);
        }
    }

private:
    struct Holder {
        std::string buyer;
        int hold;
    };

    struct Ending {
        long long ends;
        int hold;
        std::string event;
        int seat;
    };

    // The soonest ending first; the older hold first on a tie.
    struct Later {
        bool operator()(const Ending& a, const Ending& b) const {
            return a.ends != b.ends ? a.ends > b.ends : a.hold > b.hold;
        }
    };

    void count(const std::string& buyer, const std::string& event, int change) {
        byBuyer_[buyer + "\n" + event] += change;
        inEvent_[event] += change;
    }

    long long now_ = 0;  // seconds on the shop's clock
    std::unordered_map<std::string, std::unordered_map<int, Holder>> holder_;  // event id -> seat -> who holds it
    std::unordered_map<std::string, int> byBuyer_;                            // buyer and event id -> seats held
    std::unordered_map<std::string, int> inEvent_;                            // event id -> seats held
    std::priority_queue<Ending, std::vector<Ending>, Later> ending_;
    int made_ = 0;
};
