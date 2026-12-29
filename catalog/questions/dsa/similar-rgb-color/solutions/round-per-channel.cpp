#include <cstdio>
#include <string>
using namespace std;

class Solution {
public:
    string similarRgb(string color) {
        string out = "#";
        for (int i = 1; i < 7; i += 2) {
            string pair = color.substr(i, 2);
            int v = stoi(pair, nullptr, 16);
            int raised = v + 8;
            int k = raised / 17;
            int near = k * 17;
            char tidy[3];
            snprintf(tidy, sizeof tidy, "%02X", static_cast<unsigned char>(near));
            out += tidy;
        }
        return out;
    }
};
