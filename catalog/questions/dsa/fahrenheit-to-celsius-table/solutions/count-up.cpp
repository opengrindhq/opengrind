#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> fahrenheitTable(int start, int end, int step) {
        vector<string> rows;
        for (int f = start; f <= end; f += step) {
            int product = (f - 32) * 5;
            int c = -18;  // low enough for every f from 1 up
            while (9 * (c + 1) <= product) c++;  // does one degree more still fit?
            rows.push_back(to_string(f) + " " + to_string(c));
        }
        return rows;
    }
};
