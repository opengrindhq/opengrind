#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class MyCalendarTwo {
    vector<pair<int, int>> bookings;  // every accepted event

public:
    MyCalendarTwo() {}

    bool book(int startTime, int endTime) {
        // Sweep the start and end moments of every event, the new one included. At the same moment an end
        // sorts before a start, so an event that starts where another ends isn't counted as overlapping it.
        vector<pair<int, int>> steps = {{startTime, 1}, {endTime, -1}};
        for (auto [s, e] : bookings) {
            steps.push_back({s, 1});
            steps.push_back({e, -1});
        }
        sort(steps.begin(), steps.end());
        int openEvents = 0;
        for (auto [moment, change] : steps) {
            openEvents += change;
            if (openEvents >= 3) return false;
        }
        bookings.push_back({startTime, endTime});
        return true;
    }
};
