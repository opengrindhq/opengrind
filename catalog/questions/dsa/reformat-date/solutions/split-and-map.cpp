#include <cstdio>
#include <sstream>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string reformatDate(string date) {
        static const vector<string> months = {"Jan", "Feb", "Mar", "Apr", "May", "Jun",
                                              "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"};
        istringstream parts(date);
        string dayPart, monthPart, yearPart;
        parts >> dayPart >> monthPart >> yearPart;
        string digits = dayPart.substr(0, dayPart.size() - 2);  // the suffix is always two letters
        int day = stoi(digits);
        int place = 0;  // places start at 0
        for (int i = 0; i < 12; i++) {
            if (months[i] == monthPart) place = i;
        }
        int month = place + 1;
        string monthText = toText(month);
        string dayText = toText(day);
        string answer = yearPart + "-" + monthText + "-" + dayText;
        return answer;
    }

private:
    string toText(int number) {
        char text[12];  // room for any int
        snprintf(text, sizeof text, "%02d", number);  // a 0 in front when there is one digit
        return text;
    }
};
