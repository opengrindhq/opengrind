#include <iterator>
#include <map>
using namespace std;

class MyCalendar {
    map<int, int> bookings;  // start -> end, in order of start; they never overlap

public:
    MyCalendar() {}

    bool book(int startTime, int endTime) {
        auto after = bookings.lower_bound(startTime);  // first booking starting at or after the new start
        if (after != bookings.begin()) {
            int beforeEnd = prev(after)->second;
            if (beforeEnd > startTime) return false;
        }
        if (after != bookings.end()) {
            int afterStart = after->first;
            if (afterStart < endTime) return false;
        }
        bookings.emplace_hint(after, startTime, endTime);
        return true;
    }
};
