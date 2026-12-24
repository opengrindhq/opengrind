#include <utility>
#include <vector>
using namespace std;

class MyCalendar {
    vector<pair<int, int>> bookings;

public:
    MyCalendar() {}

    bool book(int startTime, int endTime) {
        for (auto& [s, e] : bookings) {
            if (s < endTime && startTime < e) return false;
        }
        bookings.push_back({startTime, endTime});
        return true;
    }
};
