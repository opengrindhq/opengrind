#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    bool checkRecord(string s) {
        for (int day = 0; day < (int)s.size(); day++) {
            int absences = count(s.begin(), s.begin() + day + 1, 'A');
            if (absences >= 2) {
                return false;
            }
            int windowStart = max(0, day - 2);
            string lastThree = s.substr(windowStart, day + 1 - windowStart);
            if (lastThree == "LLL") {
                return false;
            }
        }
        return true;
    }
};
