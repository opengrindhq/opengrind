#include <string>
using namespace std;

class Solution {
public:
    double timeDifference(string times) {
        int dash = times.find('-');
        int start = toMinutes(times.substr(0, dash));
        int end = toMinutes(times.substr(dash + 1));
        return ((end - start) % 1440 + 1440) % 1440 / 60.0;
    }

private:
    int toMinutes(const string& text) {
        int colon = text.find(':');
        int hour = stoi(text.substr(0, colon)) % 12;
        int minute = stoi(text.substr(colon + 1, 2));
        if (text[text.size() - 2] == 'p') hour += 12;
        return hour * 60 + minute;
    }
};
