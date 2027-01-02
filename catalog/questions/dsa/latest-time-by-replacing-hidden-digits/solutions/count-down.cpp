#include <string>
using namespace std;

class Solution {
public:
    string maximumTime(string time) {
        for (int total = 23 * 60 + 59; total >= 0; total--) {
            int hour = total / 60;
            int minute = total % 60;
            string candidate = to_string(hour / 10) + to_string(hour % 10) + ":" +
                               to_string(minute / 10) + to_string(minute % 10);
            int clash = -1;  // the first place where a given digit differs
            for (int place = 0; place < 5; place++) {
                if (time[place] != '?' && time[place] != candidate[place]) {
                    clash = place;
                    break;
                }
            }
            if (clash == -1) {
                return candidate;
            }
        }
        return "";
    }
};
