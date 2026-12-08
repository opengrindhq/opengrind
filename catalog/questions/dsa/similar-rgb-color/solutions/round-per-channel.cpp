#include <cstdio>
#include <string>
using namespace std;

class Solution {
public:
    string similarRgb(string color) {
        string out = "#";
        for (int i = 1; i < 7; i += 2) {
            int v = stoi(color.substr(i, 2), nullptr, 16);
            int k = (v + 8) / 17;
            char buf[3];
            snprintf(buf, sizeof buf, "%02X", k * 17);
            out += buf;
        }
        return out;
    }
};
