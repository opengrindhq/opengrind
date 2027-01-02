#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> fahrenheitTable(int start, int end, int step) {
        vector<string> rows;
        for (int f = start; f <= end; f += step) {
            int product = (f - 32) * 5;
            int c = product / 9;  // cuts toward zero
            if (product < 0 && product % 9 != 0) c--;  // so go one lower below zero
            rows.push_back(to_string(f) + " " + to_string(c));
        }
        return rows;
    }
};
