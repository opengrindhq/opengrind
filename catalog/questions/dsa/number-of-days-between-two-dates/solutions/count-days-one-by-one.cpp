#include <algorithm>
#include <cstdio>
#include <string>
using namespace std;

static bool isLeap(int year) {
    return year % 4 == 0 && (year % 100 != 0 || year % 400 == 0);
}

static int daysInMonth(int year, int month) {
    if (month == 2) return isLeap(year) ? 29 : 28;
    return month == 4 || month == 6 || month == 9 || month == 11 ? 30 : 31;
}

static string dateText(int year, int month, int day) {
    char text[40];
    snprintf(text, sizeof text, "%04d-%02d-%02d", year, month, day);
    return text;
}

class Solution {
public:
    int daysBetweenDates(string date1, string date2) {
        // Zero-padded dates in this form sort in calendar order.
        string start = min(date1, date2);
        string end = max(date1, date2);
        int year = stoi(start.substr(0, 4));
        int month = stoi(start.substr(5, 2));
        int day = stoi(start.substr(8, 2));
        string today = start;
        int steps = 0;
        while (today != end) {
            day++;
            if (day > daysInMonth(year, month)) {
                day = 1;
                month++;
                if (month > 12) {
                    month = 1;
                    year++;
                }
            }
            today = dateText(year, month, day);
            steps++;
        }
        return steps;
    }
};
