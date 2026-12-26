#include <cstdlib>
#include <string>
using namespace std;

static const int MONTH_DAYS[] = {31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31};

static bool isLeap(int year) {
    return year % 4 == 0 && (year % 100 != 0 || year % 400 == 0);
}

static int dayNumber(const string& date) {
    int year = stoi(date.substr(0, 4));
    int month = stoi(date.substr(5, 2));
    int day = stoi(date.substr(8, 2));
    int earlier = year - 1;
    int leapDays = earlier / 4 - earlier / 100 + earlier / 400;
    int inYears = 365 * earlier + leapDays;
    int inMonths = 0;
    for (int m = 1; m < month; m++) {
        int leapDay = m == 2 && isLeap(year) ? 1 : 0;
        int monthLength = MONTH_DAYS[m - 1] + leapDay;
        inMonths += monthLength;
    }
    int number = inYears + inMonths + day;
    return number;
}

class Solution {
public:
    int daysBetweenDates(string date1, string date2) {
        int first = dayNumber(date1);
        int second = dayNumber(date2);
        int gap = abs(second - first);
        return gap;
    }
};
