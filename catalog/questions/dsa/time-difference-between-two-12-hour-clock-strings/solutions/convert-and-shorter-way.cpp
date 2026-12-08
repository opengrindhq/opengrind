#include <string>
using namespace std;

class Solution {
public:
    int toMinutes(const string& text) {
        string suffix = text.substr(text.size() - 2);
        string body = text.substr(0, text.size() - 2);
        size_t colon = body.find(':');
        int hour = stoi(body.substr(0, colon));
        int minute = colon == string::npos ? 0 : stoi(body.substr(colon + 1));
        return (hour % 12 + (suffix == "pm" ? 12 : 0)) * 60 + minute;
    }

    string timeDifference(string first, string second) {
        int gap = ((toMinutes(second) - toMinutes(first)) % 1440 + 1440) % 1440;
        string hours = to_string(gap / 60);
        string minutes = to_string(gap % 60);
        return (hours.size() < 2 ? "0" : "") + hours + ":" + (minutes.size() < 2 ? "0" : "") + minutes;
    }
};
