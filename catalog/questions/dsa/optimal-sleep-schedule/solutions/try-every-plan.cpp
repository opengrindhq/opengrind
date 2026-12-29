#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    int hours, low, high;
    vector<int> sleeps;
    vector<int> wakes;
    int most = 0;

    void tryFrom(int night, int hour) {
        if (night == (int)sleeps.size()) {
            int good = 0;
            for (int wake : wakes) {
                if (wake >= low && wake <= high) good++;
            }
            most = max(most, good);
            return;
        }
        for (int sleep : {sleeps[night], sleeps[night] - 1}) {
            int wake = (hour + sleep) % hours;
            wakes.push_back(wake);
            tryFrom(night + 1, wake);
            wakes.pop_back();
        }
    }

public:
    int maxGoodWakeups(int hours, int low, int high, vector<int>& sleeps) {
        // Try both sleeps on every night, and keep the most good wake-ups of any plan.
        this->hours = hours;
        this->low = low;
        this->high = high;
        this->sleeps = sleeps;
        wakes.clear();
        most = 0;
        tryFrom(0, 0);
        return most;
    }
};
