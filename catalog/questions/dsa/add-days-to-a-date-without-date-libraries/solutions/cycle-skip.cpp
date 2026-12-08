#include <vector>
using namespace std;

class Solution {
public:
    vector<int> addDays(int year, int month, int day, int days) {
        int cycles = days / 146097;
        year += 400 * cycles;
        days -= 146097 * cycles;

        int pos = day + days;
        for (int m = 1; m < month; m++) pos += monthLength(year, m);

        while (pos > yearLength(year)) {
            pos -= yearLength(year);
            year++;
        }

        int mon = 1;
        while (pos > monthLength(year, mon)) {
            pos -= monthLength(year, mon);
            mon++;
        }
        return {year, mon, pos};
    }

private:
    static bool isLeap(int y) {
        return y % 4 == 0 && (y % 100 != 0 || y % 400 == 0);
    }
    static int yearLength(int y) {
        return isLeap(y) ? 366 : 365;
    }
    static int monthLength(int y, int m) {
        if (m == 2) return isLeap(y) ? 29 : 28;
        return (m == 4 || m == 6 || m == 9 || m == 11) ? 30 : 31;
    }
};
