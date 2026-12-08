#include <string>
using namespace std;

class Solution {
public:
    bool checkRecord(string s) {
        int absences = 0;
        int lateRun = 0;
        for (char day : s) {
            if (day == 'A') {
                absences++;
            }
            if (day == 'L') {
                lateRun++;
                if (lateRun >= 3) {
                    return false;
                }
            } else {
                lateRun = 0;
            }
        }
        return absences < 2;
    }
};
