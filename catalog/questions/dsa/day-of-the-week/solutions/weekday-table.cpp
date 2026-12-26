#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string dayOfTheWeek(int day, int month, int year) {
        vector<string> names = {"Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"};
        int offsets[] = {0, 3, 2, 5, 0, 3, 5, 1, 4, 6, 2, 4};
        if (month < 3) {
            year--;  // January and February close the year that began in March
        }
        int leapDays = year / 4 - year / 100 + year / 400;
        int total = year + leapDays + offsets[month - 1] + day;
        return names[total % 7];
    }
};
