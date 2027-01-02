#include <string>
using namespace std;

class Solution {
public:
    int toMinutes(const string& clock) {
        string suffix = clock.substr(clock.size() - 2);
        string body = clock.substr(0, clock.size() - 2);
        size_t colon = body.find(':');
        int minute = colon == string::npos ? 0 : stoi(body.substr(colon + 1));
        int hour = stoi(body.substr(0, colon)) % 12 + (suffix == "pm" ? 12 : 0);
        int total = hour * 60 + minute;
        return total;
    }

    string timeDifference(string first, string second) {
        int start = toMinutes(first);
        int finish = toMinutes(second);
        int difference = finish - start;
        int gap = (difference % 1440 + 1440) % 1440;
        string hours = to_string(gap / 60);
        string minutes = to_string(gap % 60);
        return (hours.size() < 2 ? "0" : "") + hours + ":" + (minutes.size() < 2 ? "0" : "") + minutes;
    }
};
