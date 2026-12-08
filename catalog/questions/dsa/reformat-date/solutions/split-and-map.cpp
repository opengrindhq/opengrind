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
        string dayPart, monthName, yearPart;
        parts >> dayPart >> monthName >> yearPart;
        int day = stoi(dayPart);
        int month = 0;
        for (int i = 0; i < 12; i++) {
            if (months[i] == monthName) month = i + 1;
        }
        int year = stoi(yearPart);
        char buffer[16];
        snprintf(buffer, sizeof buffer, "%04d-%02d-%02d", year, month, day);
        return buffer;
    }
};
