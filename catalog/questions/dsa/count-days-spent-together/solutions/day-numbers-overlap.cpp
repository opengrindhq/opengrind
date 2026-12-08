#include <algorithm>
#include <string>
using namespace std;

class Solution {
    static int dayNumber(const string& date) {
        static const int monthLengths[] = {31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31};
        int month = stoi(date.substr(0, 2));
        int day = stoi(date.substr(3, 2));
        int total = day;
        for (int m = 0; m < month - 1; m++) total += monthLengths[m];
        return total;
    }

public:
    int countDaysTogether(string arriveAlice, string leaveAlice, string arriveBob, string leaveBob) {
        int first = max(dayNumber(arriveAlice), dayNumber(arriveBob));
        int last = min(dayNumber(leaveAlice), dayNumber(leaveBob));
        return max(0, last - first + 1);
    }
};
