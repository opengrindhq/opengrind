#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int convertTime(string current, string correct) {
        int gap = toMinutes(correct) - toMinutes(current);
        int operations = 0;
        for (int step : {60, 15, 5, 1}) {
            operations += gap / step;
            gap %= step;
        }
        return operations;
    }

private:
    int toMinutes(const string& clock) {
        return stoi(clock.substr(0, 2)) * 60 + stoi(clock.substr(3, 2));
    }
};
