#include <map>
using namespace std;

class MyCalendar {
    map<int, int> bookings;  // start -> end; the bookings never overlap

public:
    MyCalendar() {}

    bool book(int startTime, int endTime) {
        auto next = bookings.lower_bound(startTime);  // first booking starting at or after the new start
        if (next != bookings.end() && next->first < endTime) return false;
        if (next != bookings.begin()) {
            auto prev = std::prev(next);  // the booking that starts just before the new start
            if (prev->second > startTime) return false;
        }
        bookings[startTime] = endTime;
        return true;
    }
};
