#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class MyCalendarThree {
    // Each change is a (time, change) pair. A start is +1 and an end is -1, so an end sorts first at a tie.
    vector<pair<int, int>> changes;

public:
    MyCalendarThree() {}

    int book(int startTime, int endTime) {
        changes.push_back({startTime, 1});
        changes.push_back({endTime, -1});
        sort(changes.begin(), changes.end());
        int running = 0, best = 0;
        for (const auto& [time, change] : changes) {
            running += change;
            best = max(best, running);
        }
        return best;
    }
};
