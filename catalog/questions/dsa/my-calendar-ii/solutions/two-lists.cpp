#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class MyCalendarTwo {
    // Every accepted booking, and the stretches of the calendar already covered twice.
    vector<pair<int, int>> bookings, doubles;

public:
    MyCalendarTwo() {}

    bool book(int startTime, int endTime) {
        for (auto [s, e] : doubles) {
            if (s < endTime && startTime < e) return false;
        }
        for (auto [s, e] : bookings) {
            int lo = max(s, startTime), hi = min(e, endTime);
            if (lo < hi) doubles.push_back({lo, hi});
        }
        bookings.push_back({startTime, endTime});
        return true;
    }
};
