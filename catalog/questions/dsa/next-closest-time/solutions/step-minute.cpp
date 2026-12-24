#include <cstdio>
#include <string>
using namespace std;

class Solution {
public:
    string nextClosestTime(string time) {
        string allowed = {time[0], time[1], time[3], time[4]};
        int now = stoi(time.substr(0, 2)) * 60 + stoi(time.substr(3));
        for (int step = 1; step <= 1440; step++) {
            int t = (now + step) % 1440;
            char text[16];
            snprintf(text, sizeof text, "%02d:%02d", t / 60, t % 60);
            bool fits = true;
            for (int i : {0, 1, 3, 4})
                if (allowed.find(text[i]) == string::npos) fits = false;
            if (fits) return text;
        }
        return time;
    }
};
