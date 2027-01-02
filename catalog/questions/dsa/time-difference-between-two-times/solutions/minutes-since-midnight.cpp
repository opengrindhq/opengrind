#include <string>
using namespace std;

class Solution {
public:
    double timeDifference(string times) {
        int dash = times.find('-');
        int start = toMinutes(times.substr(0, dash));
        int end = toMinutes(times.substr(dash + 1));
        int gap = end - start;
        // An end before the start is on the next day. The remainder adds that day.
        // % keeps a minus sign here, so add 1440 and take it again.
        int forward = (gap % 1440 + 1440) % 1440;
        return forward / 60.0;
    }

private:
    int toMinutes(const string& text) {
        int colon = text.find(':');
        // 12 begins each half of the day, so it counts as 0.
        int hour = stoi(text.substr(0, colon)) % 12;
        int minute = stoi(text.substr(colon + 1, 2));
        if (text[text.size() - 2] == 'p') hour += 12;
        int total = hour * 60 + minute;
        return total;
    }
};
