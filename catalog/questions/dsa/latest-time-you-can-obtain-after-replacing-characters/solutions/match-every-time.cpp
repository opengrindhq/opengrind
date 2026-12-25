#include <string>
using namespace std;

class Solution {
public:
    string findLatestTime(string s) {
        for (int minutes = 11 * 60 + 59; minutes >= 0; minutes--) {
            int hour = minutes / 60, minute = minutes % 60;
            string candidate = {char('0' + hour / 10), char('0' + hour % 10), ':',
                                char('0' + minute / 10), char('0' + minute % 10)};
            bool matches = true;
            for (int i = 0; i < 5; i++) {
                if (s[i] != '?' && s[i] != candidate[i]) {
                    matches = false;
                }
            }
            if (matches) {
                return candidate;
            }
        }
        return "";
    }
};
