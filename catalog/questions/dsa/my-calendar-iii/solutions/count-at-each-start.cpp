#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class MyCalendarThree {
    vector<pair<int, int>> bookings;

public:
    MyCalendarThree() {}

    int book(int startTime, int endTime) {
        bookings.push_back({startTime, endTime});
        int best = 0;
        for (const auto& booking : bookings) {
            int p = booking.first;
            int covering = 0;
            for (const auto& [s, e] : bookings) {
                if (s <= p && p < e) covering++;
            }
            best = max(best, covering);
        }
        return best;
    }
};
