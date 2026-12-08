// Seat holds: a buyer keeps seats for ten minutes while they decide, on the shop's own clock.
#pragma once

#include <algorithm>
#include <string>
#include <unordered_set>
#include <vector>

class Holds {
public:
    static constexpr int HOLD_SECONDS = 600;
    static constexpr int MOST_SEATS_HELD = 6;

    const std::string* holder(const std::string& event, int seat) const {
        for (const Hold& hold : holds_) {
            if (hold.event == event && hold.seats.count(seat) > 0) return &hold.buyer;
        }
        return nullptr;
    }

    int heldIn(const std::string& event) const {
        int n = 0;
        for (const Hold& hold : holds_) {
            if (hold.event == event) n += static_cast<int>(hold.seats.size());
        }
        return n;
    }

    int heldBy(const std::string& buyer, const std::string& event) const {
        int n = 0;
        for (const Hold& hold : holds_) {
            if (hold.buyer == buyer && hold.event == event) n += static_cast<int>(hold.seats.size());
        }
        return n;
    }

    void hold(const std::string& buyer, const std::string& event, const std::vector<int>& seats) {
        holds_.push_back(Hold{buyer, event, std::unordered_set<int>(seats.begin(), seats.end()), now_ + HOLD_SECONDS});
    }

    void release(const std::string& event, int seat) {
        for (Hold& hold : holds_) {
            if (hold.event == event) hold.seats.erase(seat);
        }
        holds_.erase(std::remove_if(holds_.begin(), holds_.end(), [](const Hold& hold) { return hold.seats.empty(); }),
                     holds_.end());
    }

    void advance(int seconds) {
        now_ += seconds;
        holds_.erase(std::remove_if(holds_.begin(), holds_.end(), [&](const Hold& hold) { return hold.ends <= now_; }),
                     holds_.end());
    }

private:
    struct Hold {
        std::string buyer;
        std::string event;
        std::unordered_set<int> seats;
        long long ends;
    };

    long long now_ = 0;
    std::vector<Hold> holds_;
};
