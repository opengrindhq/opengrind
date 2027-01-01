#include <string>
using namespace std;

class Solution {
public:
    int convertTime(string current, string correct) {
        int gap = toMinutes(correct) - toMinutes(current);
        int left = gap;
        int operations = 0;
        for (int step : {60, 15, 5, 1}) {
            int count = left / step;  // as many of this size as fit
            operations += count;
            left %= step;  // less than one step of this size remains
        }
        return operations;
    }

private:
    int toMinutes(const string& clock) {
        return stoi(clock.substr(0, 2)) * 60 + stoi(clock.substr(3, 2));
    }
};
