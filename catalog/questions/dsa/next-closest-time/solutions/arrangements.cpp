#include <cstdio>
#include <string>
using namespace std;

class Solution {
public:
    string nextClosestTime(string time) {
        string digits = {time[0], time[1], time[3], time[4]};
        int now = stoi(time.substr(0, 2)) * 60 + stoi(time.substr(3));
        int bestGap = 1441, best = now;
        for (char a : digits)
            for (char b : digits)
                for (char c : digits)
                    for (char d : digits) {
                        int hour = stoi(string() + a + b);
                        int minute = stoi(string() + c + d);
                        if (hour >= 24 || minute >= 60) continue;
                        int t = hour * 60 + minute;
                        int gap = ((t - now) % 1440 + 1440) % 1440;
                        if (gap == 0) gap = 1440;
                        if (gap < bestGap) { bestGap = gap; best = t; }
                    }
        char buf[6];
        snprintf(buf, sizeof buf, "%02d:%02d", best / 60, best % 60);
        return buf;
    }
};
