#include <string>
using namespace std;

class Solution {
    static int dayNumber(const string& date) {
        static const int monthLengths[] = {31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31};
        int month = stoi(date.substr(0, 2));
        int day = stoi(date.substr(3, 2));
        int before = 0;
        for (int m = 0; m < month - 1; m++) before += monthLengths[m];
        int number = before + day;
        return number;
    }

public:
    int countDaysTogether(string arriveAlice, string leaveAlice, string arriveBob, string leaveBob) {
        int aliceFirst = dayNumber(arriveAlice), aliceLast = dayNumber(leaveAlice);
        int bobFirst = dayNumber(arriveBob), bobLast = dayNumber(leaveBob);
        int shared = 0;
        for (int day = aliceFirst; day <= aliceLast; day++) {
            if (bobFirst <= day && day <= bobLast) shared++;
        }
        return shared;
    }
};
