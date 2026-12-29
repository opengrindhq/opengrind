#include <string>
using namespace std;

class Solution {
public:
    int countTime(string time) {
        int hours = countMatches(time.substr(0, 2), 24);
        int minutes = countMatches(time.substr(3, 2), 60);
        int answer = hours * minutes;
        return answer;
    }

private:
    int countMatches(const string& pattern, int limit) {
        int total = 0;
        for (int value = 0; value < limit; value++) {
            int tens = value / 10;
            int ones = value % 10;
            bool tensFit = pattern[0] == '?' || pattern[0] - '0' == tens;
            bool onesFit = pattern[1] == '?' || pattern[1] - '0' == ones;
            if (tensFit && onesFit) {
                total++;
            }
        }
        return total;
    }
};
