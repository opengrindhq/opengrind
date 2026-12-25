#include <string>
#include <vector>
using namespace std;

class Solution {
    bool isLeap(int y) {
        return y % 4 == 0 && (y % 100 != 0 || y % 400 == 0);
    }

public:
    string dayOfTheWeek(int day, int month, int year) {
        vector<string> names = {"Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"};

        // 1 January 1971 was a Friday, which is index 5 in names.
        // newYear and nextFirst only follow the count along: the answer needs just the total.
        int inYears = 0;
        string newYear = names[(5 + inYears) % 7];
        for (int y = 1971; y < year; y++) {
            int yearLength = isLeap(y) ? 366 : 365;
            inYears += yearLength;
            newYear = names[(5 + inYears) % 7];  // 1 January of the next year
        }

        int monthDays[] = {31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31};
        int inMonths = 0;
        string nextFirst = newYear;
        for (int m = 1; m < month; m++) {
            int monthLength = monthDays[m - 1];
            if (m == 2 && isLeap(year)) {
                monthLength++;
            }
            inMonths += monthLength;
            nextFirst = names[(5 + inYears + inMonths) % 7];  // the 1st of the next month
        }

        int rest = day - 1;
        int total = inYears + inMonths + rest;
        return names[(5 + total) % 7];
    }
};
