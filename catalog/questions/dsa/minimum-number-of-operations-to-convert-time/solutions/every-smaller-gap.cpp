#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int convertTime(string current, string correct) {
        int gap = toMinutes(correct) - toMinutes(current);
        vector<int> fewest(gap + 1, 0);  // fewest[t]: the fewest operations that cover t minutes
        for (int total = 1; total <= gap; total++) {
            int best = fewest[total - 1] + 1;  // a step of 1 always fits
            for (int step : {5, 15, 60}) {
                if (step <= total) {
                    best = min(best, fewest[total - step] + 1);
                }
            }
            fewest[total] = best;
        }
        return fewest[gap];
    }

private:
    int toMinutes(const string& clock) {
        return stoi(clock.substr(0, 2)) * 60 + stoi(clock.substr(3, 2));
    }
};
