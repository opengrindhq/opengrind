#include <cstdio>
#include <cstdlib>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string similarRgb(string color) {
        string out = "#";
        for (int i = 1; i < 7; i += 2) {
            string pair = color.substr(i, 2);
            int v = stoi(pair, nullptr, 16);
            vector<int> gaps;
            int best = 0;
            for (int d = 0; d < 16; d++) {
                int gap = abs(v - d * 17);
                gaps.push_back(gap);
                if (gap < gaps[best]) best = d;
            }
            char tidy[3];
            snprintf(tidy, sizeof tidy, "%02X", static_cast<unsigned char>(best * 17));
            out += tidy;
        }
        return out;
    }
};
