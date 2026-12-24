#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string nextClosestTime(string time) {
        string digits = {time[0], time[1], time[3], time[4]};
        int now = stoi(time.substr(0, 2)) * 60 + stoi(time.substr(3));
        vector<string> hours, minutes;
        for (char a : digits)
            for (char b : digits) {
                string pair = string() + a + b;
                if (stoi(pair) < 24) hours.push_back(pair);
                if (stoi(pair) < 60) minutes.push_back(pair);
            }
        int bestGap = 1441;
        string best = time;
        for (const string& hour : hours)
            for (const string& minute : minutes) {
                int t = stoi(hour) * 60 + stoi(minute);
                int ahead = t - now;
                int gap = ahead > 0 ? ahead : ahead + 1440;
                if (gap < bestGap) { bestGap = gap; best = hour + ":" + minute; }
            }
        return best;
    }
};
